using mediaProject.Interfaces;
using mediaProject.Models;
using mediaProject.Enums;
using mediaProject.DTOs;

using TaskStatusEnum = global::mediaProject.Enums.MediaTaskStatus;

namespace mediaProject.Services;

public class InMemoryTaskService : ITaskService
{
    private readonly InMemoryStore _store;

    public InMemoryTaskService(InMemoryStore store)
    {
        _store = store;
        _store.SeedIfEmpty();
    }

    public Task<MediaTask> CreateTaskAsync(string title, string description, int assigneeId, DateTime deadline, int sectionId, int createdById)
    {
        if (!_store.Users.TryGetValue(assigneeId, out var assignee))
            throw new InvalidOperationException("Исполнитель не найден");

        if (!_store.Sections.TryGetValue(sectionId, out var section))
            throw new InvalidOperationException("Раздел не найден");

        var now = DateTime.UtcNow;

        var task = new MediaTask
        {
            Id = _store.NextTaskId(),
            Title = title,
            Description = description,
            AssigneeId = assigneeId,
            Assignee = assignee,
            Deadline = deadline,
            CreatedAt = now,
            UpdatedAt = now,
            Status = TaskStatusEnum.New,
            SectionId = sectionId,
            Section = section
        };

        _store.Tasks[task.Id] = task;
        section.Tasks.Add(task);
        assignee.AssignedTasks.Add(task);

        return Task.FromResult(task);
    }

    public Task<MediaTask?> GetTaskByIdAsync(int taskId)
    {
        _store.Tasks.TryGetValue(taskId, out var task);
        return Task.FromResult(task);
    }

    public Task<IEnumerable<MediaTask>> GetAllTasksAsync()
    {
        return Task.FromResult<IEnumerable<MediaTask>>(_store.Tasks.Values.OrderBy(t => t.Id).ToArray());
    }

    public Task<IEnumerable<MediaTask>> GetTasksBySectionAsync(int sectionId)
    {
        var tasks = _store.Tasks.Values.Where(t => t.SectionId == sectionId).ToArray();
        return Task.FromResult<IEnumerable<MediaTask>>(tasks);
    }

    public Task<IEnumerable<MediaTask>> GetTasksByAssigneeAsync(int assigneeId)
    {
        var tasks = _store.Tasks.Values.Where(t => t.AssigneeId == assigneeId).ToArray();
        return Task.FromResult<IEnumerable<MediaTask>>(tasks);
    }

    public Task<IEnumerable<MediaTask>> GetTasksByStatusAsync(global::mediaProject.Enums.MediaTaskStatus status)
    {
        var tasks = _store.Tasks.Values.Where(t => t.Status == status).ToArray();
        return Task.FromResult<IEnumerable<MediaTask>>(tasks);
    }

    public Task<IEnumerable<MediaTask>> FilterTasksAsync(int? sectionId, int? assigneeId, global::mediaProject.Enums.MediaTaskStatus? status)
    {
        IEnumerable<MediaTask> query = _store.Tasks.Values;

        if (sectionId.HasValue)
            query = query.Where(t => t.SectionId == sectionId.Value);
        if (assigneeId.HasValue)
            query = query.Where(t => t.AssigneeId == assigneeId.Value);
        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        return Task.FromResult(query.OrderBy(t => t.Id).ToArray().AsEnumerable());
    }

    public Task<bool> UpdateTaskStatusAsync(int taskId, global::mediaProject.Enums.MediaTaskStatus newStatus, int userId)
    {
        if (!_store.Tasks.TryGetValue(taskId, out var task))
            return Task.FromResult(false);

        // Minimal rule: assignee or Director can change status
        var isTeamMember = _store.TaskTeams.TryGetValue(taskId, out var teamMap)
            && teamMap.Values.Any(set => set.Contains(userId));

        if (task.AssigneeId != userId
            && !isTeamMember
            && (!_store.Users.TryGetValue(userId, out var requester) || requester.Role != UserRole.Director))
            return Task.FromResult(false);

        task.Status = newStatus;
        task.UpdatedAt = DateTime.UtcNow;
        return Task.FromResult(true);
    }

    public Task<bool> UpdateTaskTeamAsync(int taskId, UpdateTaskTeamDto dto, int requestingUserId)
    {
        if (!_store.Tasks.TryGetValue(taskId, out var task))
            return Task.FromResult(false);

        if (!_store.Users.TryGetValue(requestingUserId, out var requester))
            return Task.FromResult(false);

        var isSectionProducer = requester.Role == UserRole.SectionProducer
            && _store.Sections.TryGetValue(task.SectionId, out var section)
            && section.ProducerId == requestingUserId;

        if (requester.Role != UserRole.Director && !isSectionProducer)
            return Task.FromResult(false);

        var roleMap = new Dictionary<UserRole, HashSet<int>>
        {
            [UserRole.Director] = dto.Directors?.Select(x => x).ToHashSet() ?? new HashSet<int>(),
            [UserRole.Journalist] = dto.Journalists?.Select(x => x).ToHashSet() ?? new HashSet<int>(),
            [UserRole.Videographer] = dto.Videographers?.Select(x => x).ToHashSet() ?? new HashSet<int>(),
            [UserRole.Designer] = dto.Designers?.Select(x => x).ToHashSet() ?? new HashSet<int>(),
            [UserRole.Photographer] = dto.Photographers?.Select(x => x).ToHashSet() ?? new HashSet<int>()
        };

        _store.TaskTeams[taskId] = roleMap;
        return Task.FromResult(true);
    }

    public Task<TaskTeamDto> GetTaskTeamAsync(int taskId)
    {
        if (!_store.TaskTeams.TryGetValue(taskId, out var roleMap))
            return Task.FromResult(new TaskTeamDto());

        int[] Get(UserRole role) => roleMap.TryGetValue(role, out var ids) ? ids.ToArray() : Array.Empty<int>();

        return Task.FromResult(new TaskTeamDto
        {
            Directors = Get(UserRole.Director),
            Journalists = Get(UserRole.Journalist),
            Videographers = Get(UserRole.Videographer),
            Designers = Get(UserRole.Designer),
            Photographers = Get(UserRole.Photographer)
        });
    }

    public Task<bool> AssignTaskAsync(int taskId, int assigneeId, int requestingUserId)
    {
        if (!_store.Tasks.TryGetValue(taskId, out var task))
            return Task.FromResult(false);

        if (!_store.Users.TryGetValue(assigneeId, out var assignee))
            return Task.FromResult(false);

        // Minimal rule: Director or section producer
        if (!_store.Users.TryGetValue(requestingUserId, out var requester))
            return Task.FromResult(false);

        if (requester.Role != UserRole.Director && requester.Role != UserRole.SectionProducer)
            return Task.FromResult(false);

        task.AssigneeId = assigneeId;
        task.Assignee = assignee;
        task.UpdatedAt = DateTime.UtcNow;
        return Task.FromResult(true);
    }

    public Task<bool> UpdateTaskAsync(int taskId, string? title, string? description, DateTime? deadline)
    {
        if (!_store.Tasks.TryGetValue(taskId, out var task))
            return Task.FromResult(false);

        if (!string.IsNullOrWhiteSpace(title))
            task.Title = title;
        if (description != null)
            task.Description = description;
        if (deadline.HasValue)
            task.Deadline = deadline.Value;

        task.UpdatedAt = DateTime.UtcNow;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteTaskAsync(int taskId, int userId)
    {
        // Minimal rule: only Director
        if (!_store.Users.TryGetValue(userId, out var requester) || requester.Role != UserRole.Director)
            return Task.FromResult(false);

        return Task.FromResult(_store.Tasks.TryRemove(taskId, out _));
    }

    public Task<IEnumerable<MediaTask>> GetTasksForUserCabinetAsync(int userId)
    {
        var tasks = _store.Tasks.Values.Where(t =>
        {
            if (t.AssigneeId == userId)
                return true;

            if (_store.TaskTeams.TryGetValue(t.Id, out var teamMap))
                return teamMap.Values.Any(set => set.Contains(userId));

            return false;
        }).OrderByDescending(t => t.CreatedAt).ToArray();

        return Task.FromResult<IEnumerable<MediaTask>>(tasks);
    }

    public Task<IEnumerable<MediaTask>> GetOverdueTasksAsync()
    {
        var now = DateTime.UtcNow;
        var tasks = _store.Tasks.Values.Where(t => t.Deadline < now && t.Status != TaskStatusEnum.Accepted && t.Status != TaskStatusEnum.Published).ToArray();
        return Task.FromResult<IEnumerable<MediaTask>>(tasks);
    }

    public Task<IEnumerable<MediaTask>> GetTasksWithApproachingDeadlineAsync(int hoursThreshold)
    {
        var until = DateTime.UtcNow.AddHours(hoursThreshold);
        var now = DateTime.UtcNow;
        var tasks = _store.Tasks.Values.Where(t => t.Deadline >= now && t.Deadline <= until).ToArray();
        return Task.FromResult<IEnumerable<MediaTask>>(tasks);
    }
}
