using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using mediaProject.Data;
using mediaProject.Enums;
using mediaProject.Interfaces;
using mediaProject.Models;

namespace mediaProject.Services;

public class EfReportService : IReportService
{
    private readonly MediaDbContext _db;

    public EfReportService(MediaDbContext db)
    {
        _db = db;
    }

    public async Task<Report> GenerateReportAsync(DateTime startDate, DateTime endDate, int? sectionId, int createdById)
    {
        var creator = await _db.Users.FirstOrDefaultAsync(u => u.Id == createdById);
        if (creator == null)
            throw new InvalidOperationException("Пользователь не найден");

        var tasksQuery = _db.Tasks.Where(t => t.CreatedAt >= startDate && t.CreatedAt <= endDate);
        if (sectionId.HasValue)
            tasksQuery = tasksQuery.Where(t => t.SectionId == sectionId.Value);

        var tasks = await tasksQuery.ToListAsync();
        var completed = tasks.Where(t => t.Status is MediaTaskStatus.Accepted or MediaTaskStatus.Published).ToList();

        var report = new Report
        {
            Title = $"Отчет {startDate:yyyy-MM-dd} - {endDate:yyyy-MM-dd}",
            StartDate = startDate,
            EndDate = endDate,
            SectionId = sectionId,
            TasksCreated = tasks.Count,
            TasksCompleted = completed.Count,
            TasksOnTime = completed.Count(t => t.UpdatedAt <= t.Deadline),
            TasksOverdue = completed.Count(t => t.UpdatedAt > t.Deadline),
            JsonData = JsonSerializer.Serialize(new { Total = tasks.Count, Completed = completed.Count }),
            CreatedAt = DateTime.UtcNow,
            CreatedById = createdById,
            CreatedBy = creator
        };

        _db.Reports.Add(report);
        await _db.SaveChangesAsync();
        return report;
    }

    public async Task<Report?> GetReportByIdAsync(int reportId)
    {
        return await _db.Reports
            .Include(r => r.Section)
            .Include(r => r.CreatedBy)
            .FirstOrDefaultAsync(r => r.Id == reportId);
    }

    public async Task<IEnumerable<Report>> GetAllReportsAsync()
    {
        return await _db.Reports
            .Include(r => r.Section)
            .Include(r => r.CreatedBy)
            .OrderByDescending(r => r.Id)
            .ToListAsync();
    }

    public async Task<IEnumerable<Report>> GetReportsBySectionAsync(int sectionId)
    {
        return await _db.Reports
            .Where(r => r.SectionId == sectionId)
            .OrderByDescending(r => r.Id)
            .ToListAsync();
    }

    public async Task<TaskStatistics> GetTaskStatisticsAsync(DateTime startDate, DateTime endDate, int? sectionId = null)
    {
        var tasksQuery = _db.Tasks.Where(t => t.CreatedAt >= startDate && t.CreatedAt <= endDate);
        if (sectionId.HasValue)
            tasksQuery = tasksQuery.Where(t => t.SectionId == sectionId.Value);

        var tasks = await tasksQuery.ToListAsync();
        var completed = tasks.Where(t => t.Status is MediaTaskStatus.Accepted or MediaTaskStatus.Published).ToList();

        var avgCompletion = completed.Count == 0
            ? 0
            : completed.Average(t => (t.UpdatedAt - t.CreatedAt).TotalHours);

        var byStatus = tasks
            .GroupBy(t => t.Status.ToString())
            .ToDictionary(g => g.Key, g => g.Count());

        return new TaskStatistics
        {
            TotalTasksCreated = tasks.Count,
            TotalTasksCompleted = completed.Count,
            TasksOnTime = completed.Count(t => t.UpdatedAt <= t.Deadline),
            TasksOverdue = completed.Count(t => t.UpdatedAt > t.Deadline),
            AverageCompletionTime = avgCompletion,
            TasksByStatus = byStatus
        };
    }

    public async Task<IEnumerable<UserActivity>> GetUserActivityAsync(DateTime startDate, DateTime endDate)
    {
        var users = await _db.Users.ToListAsync();
        var tasks = await _db.Tasks.Where(t => t.CreatedAt >= startDate && t.CreatedAt <= endDate).ToListAsync();
        var comments = await _db.TaskComments.Where(c => c.CreatedAt >= startDate && c.CreatedAt <= endDate).ToListAsync();
        var attachments = await _db.TaskAttachments.Where(a => a.UploadedAt >= startDate && a.UploadedAt <= endDate).ToListAsync();

        return users.Select(u => new UserActivity
        {
            UserId = u.Id,
            UserName = u.FullName,
            TasksCompleted = tasks.Count(t => t.AssigneeId == u.Id && t.Status is MediaTaskStatus.Accepted or MediaTaskStatus.Published),
            TasksInProgress = tasks.Count(t => t.AssigneeId == u.Id && t.Status == MediaTaskStatus.InProgress),
            CommentsAdded = comments.Count(c => c.AuthorId == u.Id),
            FilesUploaded = attachments.Count(a => a.UploadedById == u.Id)
        }).ToList();
    }

    public async Task<CuratorDashboard> GetCuratorDashboardAsync()
    {
        var tasks = await _db.Tasks.Include(t => t.Section).ToListAsync();
        var published = tasks.Where(t => t.Status == MediaTaskStatus.Published).ToList();
        var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

        return new CuratorDashboard
        {
            TotalPublications = published.Count,
            PublicationsThisMonth = published.Count(t => t.UpdatedAt >= monthStart),
            ActiveTasks = tasks.Count(t => t.Status is MediaTaskStatus.New or MediaTaskStatus.InProgress or MediaTaskStatus.UnderReview),
            PlanCompletionPercentage = tasks.Count == 0 ? 0 : published.Count * 100d / tasks.Count,
            PublicationsBySections = published
                .GroupBy(t => t.Section?.Name ?? "Без рубрики")
                .ToDictionary(g => g.Key, g => g.Count())
        };
    }

    public async Task<DirectorMetrics> GetDirectorMetricsAsync(DateTime startDate, DateTime endDate)
    {
        var stats = await GetTaskStatisticsAsync(startDate, endDate);
        var activity = await GetUserActivityAsync(startDate, endDate);
        var sections = await _db.Sections.ToListAsync();

        var bySections = new Dictionary<string, TaskStatistics>();
        foreach (var section in sections)
        {
            var sectionStats = await GetTaskStatisticsAsync(startDate, endDate, section.Id);
            bySections[section.Name] = sectionStats;
        }

        var users = await _db.Users.ToListAsync();

        return new DirectorMetrics
        {
            TaskStatistics = stats,
            TopPerformers = activity.OrderByDescending(a => a.TasksCompleted).Take(5).ToList(),
            StatisticsBySections = bySections,
            TotalUsers = users.Count,
            ActiveUsers = users.Count(u => u.IsActive)
        };
    }

    public async Task<string> ExportReportAsync(int reportId, string format)
    {
        var report = await GetReportByIdAsync(reportId);
        if (report == null)
            throw new InvalidOperationException("Отчет не найден");

        var payload = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        var extension = string.IsNullOrWhiteSpace(format) ? "json" : format;
        var filePath = Path.Combine(Path.GetTempPath(), $"report_{reportId}.{extension}");
        await File.WriteAllTextAsync(filePath, payload);
        return filePath;
    }
}
