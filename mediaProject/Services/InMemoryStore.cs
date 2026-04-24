using System.Collections.Concurrent;
using mediaProject.Enums;
using mediaProject.Models;

namespace mediaProject.Services;

public class InMemoryStore
{
    private int _userId;
    private int _sessionId;
    private int _sectionId;
    private int _taskId;

    public ConcurrentDictionary<int, User> Users { get; } = new();
    public ConcurrentDictionary<int, UserSession> SessionsById { get; } = new();
    public ConcurrentDictionary<string, int> SessionIdByToken { get; } = new(StringComparer.Ordinal);
    public ConcurrentDictionary<int, Section> Sections { get; } = new();
    public ConcurrentDictionary<int, MediaTask> Tasks { get; } = new();
    public ConcurrentDictionary<int, Dictionary<UserRole, HashSet<int>>> TaskTeams { get; } = new();

    public int NextUserId() => Interlocked.Increment(ref _userId);
    public int NextSessionId() => Interlocked.Increment(ref _sessionId);
    public int NextSectionId() => Interlocked.Increment(ref _sectionId);
    public int NextTaskId() => Interlocked.Increment(ref _taskId);

    public void SeedIfEmpty()
    {
        if (!Users.IsEmpty)
            return;

        var u1 = new User { Id = NextUserId(), Login = "director", FullName = "Иванов Иван Иванович", Email = "director@spbpu.ru", Role = UserRole.Director, CreatedAt = DateTime.UtcNow, PasswordHash = Hash("admin") };
        var u2 = new User { Id = NextUserId(), Login = "producer", FullName = "Петров Петр Петрович", Email = "producer@spbpu.ru", Role = UserRole.SectionProducer, CreatedAt = DateTime.UtcNow, PasswordHash = Hash("admin") };
        var u3 = new User { Id = NextUserId(), Login = "journalist", FullName = "Сидоров Сидор Сидорович", Email = "journalist@spbpu.ru", Role = UserRole.Journalist, CreatedAt = DateTime.UtcNow, PasswordHash = Hash("admin") };
        var u4 = new User { Id = NextUserId(), Login = "designer", FullName = "Николаев Петр Сергеевич", Email = "designer@spbpu.ru", Role = UserRole.Designer, CreatedAt = DateTime.UtcNow, PasswordHash = Hash("admin") };

        Users[u1.Id] = u1;
        Users[u2.Id] = u2;
        Users[u3.Id] = u3;
        Users[u4.Id] = u4;

        var section = new Section
        {
            Id = NextSectionId(),
            Name = "Общий",
            Description = "Раздел по умолчанию",
            ProducerId = u2.Id,
            Producer = u2,
            CreatedAt = DateTime.UtcNow
        };
        Sections[section.Id] = section;

        var task = new MediaTask
        {
            Id = NextTaskId(),
            Title = "Тестовая задача",
            Description = "Задача для проверки",
            AssigneeId = u3.Id,
            Assignee = u3,
            SectionId = section.Id,
            Section = section,
            Status = MediaTaskStatus.New,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(3)
        };
        Tasks[task.Id] = task;
        section.Tasks.Add(task);
        u3.AssignedTasks.Add(task);
    }

    public static string Hash(string password)
    {
        // Minimal hash for demo purposes (not for production).
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }

    public static bool Verify(string password, string hash)
    {
        return Hash(password) == hash;
    }
}
