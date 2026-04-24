using Microsoft.EntityFrameworkCore;
using mediaProject.Data;
using mediaProject.DTOs;
using mediaProject.Enums;
using mediaProject.Interfaces;
using mediaProject.Models;

namespace mediaProject.Services;

public class EfTaskService : ITaskService
{
    private const string TeamAssignmentPrefix = "TEAM_ASSIGNMENT|";
    private readonly MediaDbContext _db;

    public EfTaskService(MediaDbContext db)
    {
        _db = db;
    }

    public async Task<MediaTask> CreateTaskAsync(string title, string description, int assigneeId, DateTime deadline, int sectionId, int createdById)
    {
        var assignee = await _db.Users.FirstOrDefaultAsync(u => u.Id == assigneeId);
        if (assignee == null)
            throw new InvalidOperationException("Исполнитель не найден");

        var section = await _db.Sections.FirstOrDefaultAsync(s => s.Id == sectionId);
        if (section == null)
        {
            section = await _db.Sections.OrderBy(s => s.Id).FirstOrDefaultAsync();

            if (section == null)
            {
                var producer = await _db.Users
                    .OrderBy(u => u.Id)
                    .FirstOrDefaultAsync(u => u.Role == UserRole.SectionProducer || u.Role == UserRole.Director)
                    ?? assignee;

                section = new Section
                {
                    Name = "Общий",
                    Description = "Раздел по умолчанию",
                    ProducerId = producer.Id,
                    Producer = producer,
                    CreatedAt = DateTime.UtcNow
                };

                _db.Sections.Add(section);
                await _db.SaveChangesAsync();
            }
        }

        var now = DateTime.UtcNow;
        var task = new MediaTask
        {
            Title = title,
            Description = description,
            AssigneeId = assigneeId,
            Assignee = assignee,
            Deadline = deadline,
            CreatedAt = now,
            UpdatedAt = now,
            Status = MediaTaskStatus.New,
            SectionId = section.Id,
            Section = section
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return task;
    }

    public async Task<MediaTask?> GetTaskByIdAsync(int taskId)
    {
        return await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer)
            .Include(t => t.Attachments)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == taskId);
    }

    public async Task<IEnumerable<MediaTask>> GetAllTasksAsync()
    {
        return await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer)
            .OrderBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<IEnumerable<MediaTask>> GetTasksBySectionAsync(int sectionId)
    {
        return await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer)
            .Where(t => t.SectionId == sectionId)
            .ToListAsync();
    }

    public async Task<IEnumerable<MediaTask>> GetTasksByAssigneeAsync(int assigneeId)
    {
        return await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer)
            .Where(t => t.AssigneeId == assigneeId)
            .ToListAsync();
    }

    public async Task<IEnumerable<MediaTask>> GetTasksByStatusAsync(MediaTaskStatus status)
    {
        return await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer)
            .Where(t => t.Status == status)
            .ToListAsync();
    }

    public async Task<IEnumerable<MediaTask>> FilterTasksAsync(int? sectionId, int? assigneeId, MediaTaskStatus? status)
    {
        IQueryable<MediaTask> query = _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer);

        if (sectionId.HasValue)
            query = query.Where(t => t.SectionId == sectionId.Value);
        if (assigneeId.HasValue)
            query = query.Where(t => t.AssigneeId == assigneeId.Value);
        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        return await query.OrderBy(t => t.Id).ToListAsync();
    }

    public async Task<bool> UpdateTaskStatusAsync(int taskId, MediaTaskStatus newStatus, int userId)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null)
            return false;

        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        var isTeamMember = await _db.Notifications.AnyAsync(n =>
            n.TaskId == taskId
            && n.UserId == userId
            && n.Type == NotificationType.NewTaskAssigned
            && n.Title.StartsWith(TeamAssignmentPrefix));

        if (task.AssigneeId != userId
            && !isTeamMember
            && (requester == null || requester.Role != UserRole.Director))
            return false;

        task.Status = newStatus;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateTaskTeamAsync(int taskId, UpdateTaskTeamDto dto, int requestingUserId)
    {
        var task = await _db.Tasks.Include(t => t.Section).FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null)
            return false;

        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null)
            return false;

        var canManage = requester.Role == UserRole.Director
            || ((requester.Role == UserRole.SectionProducer || requester.Role == UserRole.Editor)
                && (task.Section?.ProducerId == requestingUserId || task.AssigneeId == requestingUserId));

        if (!canManage)
            return false;

        var roleMap = new Dictionary<UserRole, int[]>
        {
            [UserRole.Director] = dto.Directors ?? Array.Empty<int>(),
            [UserRole.Journalist] = dto.Journalists ?? Array.Empty<int>(),
            [UserRole.Videographer] = dto.Videographers ?? Array.Empty<int>(),
            [UserRole.Designer] = dto.Designers ?? Array.Empty<int>(),
            [UserRole.Photographer] = dto.Photographers ?? Array.Empty<int>()
        };

        var allUserIds = roleMap.Values.SelectMany(x => x).Distinct().ToArray();
        if (allUserIds.Length > 0)
        {
            var existingIds = await _db.Users.Where(u => allUserIds.Contains(u.Id)).Select(u => u.Id).ToListAsync();
            if (existingIds.Count != allUserIds.Length)
                throw new InvalidOperationException("Один или несколько сотрудников не найдены");
        }

        var oldAssignments = await _db.Notifications
            .Where(n => n.TaskId == taskId && n.Type == NotificationType.NewTaskAssigned && n.Title.StartsWith(TeamAssignmentPrefix))
            .ToListAsync();

        _db.Notifications.RemoveRange(oldAssignments);

        foreach (var (role, ids) in roleMap)
        {
            foreach (var userId in ids.Distinct())
            {
                _db.Notifications.Add(new Notification
                {
                    UserId = userId,
                    Type = NotificationType.NewTaskAssigned,
                    Title = $"{TeamAssignmentPrefix}{role}",
                    Message = "Назначение в команду задачи",
                    TaskId = taskId,
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false
                });
            }
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<TaskTeamDto> GetTaskTeamAsync(int taskId)
    {
        var notes = await _db.Notifications
            .Where(n => n.TaskId == taskId && n.Type == NotificationType.NewTaskAssigned && n.Title.StartsWith(TeamAssignmentPrefix))
            .ToListAsync();

        int[] Extract(UserRole role) => notes
            .Where(n => n.Title == $"{TeamAssignmentPrefix}{role}")
            .Select(n => n.UserId)
            .Distinct()
            .ToArray();

        return new TaskTeamDto
        {
            Directors = Extract(UserRole.Director),
            Journalists = Extract(UserRole.Journalist),
            Videographers = Extract(UserRole.Videographer),
            Designers = Extract(UserRole.Designer),
            Photographers = Extract(UserRole.Photographer)
        };
    }

    public async Task<bool> AssignTaskAsync(int taskId, int assigneeId, int requestingUserId)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null)
            return false;

        var assignee = await _db.Users.FirstOrDefaultAsync(u => u.Id == assigneeId);
        if (assignee == null)
            return false;

        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null)
            return false;

        if (requester.Role != UserRole.Director
            && requester.Role != UserRole.SectionProducer
            && requester.Role != UserRole.Editor)
            return false;

        task.AssigneeId = assigneeId;
        task.Assignee = assignee;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<MediaTask>> GetTasksForUserCabinetAsync(int userId)
    {
        var taskIdsFromTeam = await _db.Notifications
            .Where(n => n.UserId == userId
                        && n.TaskId.HasValue
                        && n.Type == NotificationType.NewTaskAssigned
                        && n.Title.StartsWith(TeamAssignmentPrefix))
            .Select(n => n.TaskId!.Value)
            .Distinct()
            .ToListAsync();

        return await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer)
            .Where(t => t.AssigneeId == userId || taskIdsFromTeam.Contains(t.Id))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> UpdateTaskAsync(int taskId, string? title, string? description, DateTime? deadline)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null)
            return false;

        if (!string.IsNullOrWhiteSpace(title))
            task.Title = title;
        if (description != null)
            task.Description = description;
        if (deadline.HasValue)
            task.Deadline = deadline.Value;

        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTaskAsync(int taskId, int userId)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (requester == null || requester.Role != UserRole.Director)
            return false;

        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null)
            return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<MediaTask>> GetOverdueTasksAsync()
    {
        var now = DateTime.UtcNow;
        return await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer)
            .Where(t => t.Deadline < now && t.Status != MediaTaskStatus.Accepted && t.Status != MediaTaskStatus.Published)
            .ToListAsync();
    }

    public async Task<IEnumerable<MediaTask>> GetTasksWithApproachingDeadlineAsync(int hoursThreshold)
    {
        var until = DateTime.UtcNow.AddHours(hoursThreshold);
        var now = DateTime.UtcNow;
        return await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Section)
                .ThenInclude(s => s.Producer)
            .Where(t => t.Deadline >= now && t.Deadline <= until)
            .ToListAsync();
    }
}
