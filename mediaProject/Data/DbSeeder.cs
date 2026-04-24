using Microsoft.EntityFrameworkCore;
using mediaProject.Enums;
using mediaProject.Models;

namespace mediaProject.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(MediaDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var director = new User
        {
            Login = "director",
            FullName = "Иванов Иван Иванович",
            Email = "director@spbpu.ru",
            Role = UserRole.Director,
            CreatedAt = now,
            PasswordHash = Hash("admin"),
            IsActive = true
        };

        var producer = new User
        {
            Login = "producer",
            FullName = "Петров Петр Петрович",
            Email = "producer@spbpu.ru",
            Role = UserRole.SectionProducer,
            CreatedAt = now,
            PasswordHash = Hash("admin"),
            IsActive = true
        };

        var journalist = new User
        {
            Login = "journalist",
            FullName = "Сидоров Сидор Сидорович",
            Email = "journalist@spbpu.ru",
            Role = UserRole.Journalist,
            CreatedAt = now,
            PasswordHash = Hash("admin"),
            IsActive = true
        };

        var designer = new User
        {
            Login = "designer",
            FullName = "Николаев Петр Сергеевич",
            Email = "designer@spbpu.ru",
            Role = UserRole.Designer,
            CreatedAt = now,
            PasswordHash = Hash("admin"),
            IsActive = true
        };

        db.Users.AddRange(director, producer, journalist, designer);
        await db.SaveChangesAsync();

        var section = new Section
        {
            Name = "Общий",
            Description = "Раздел по умолчанию",
            ProducerId = producer.Id,
            Producer = producer,
            CreatedAt = now
        };

        db.Sections.Add(section);
        await db.SaveChangesAsync();

        var task = new MediaTask
        {
            Title = "Тестовая задача",
            Description = "Задача для проверки",
            AssigneeId = journalist.Id,
            Assignee = journalist,
            SectionId = section.Id,
            Section = section,
            Status = MediaTaskStatus.New,
            CreatedAt = now,
            UpdatedAt = now,
            Deadline = now.AddDays(3)
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync();
    }

    private static string Hash(string password)
    {
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }
}
