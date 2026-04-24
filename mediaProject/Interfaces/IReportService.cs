using mediaProject.Models;

namespace mediaProject.Interfaces;

/// <summary>
/// Интерфейс сервиса отчетности и аналитики
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Создание отчета за период
    /// </summary>
    Task<Report> GenerateReportAsync(DateTime startDate, DateTime endDate, int? sectionId, int createdById);

    /// <summary>
    /// Получение отчета по ID
    /// </summary>
    Task<Report?> GetReportByIdAsync(int reportId);

    /// <summary>
    /// Получение всех отчетов
    /// </summary>
    Task<IEnumerable<Report>> GetAllReportsAsync();

    /// <summary>
    /// Получение отчетов по рубрике
    /// </summary>
    Task<IEnumerable<Report>> GetReportsBySectionAsync(int sectionId);

    /// <summary>
    /// Получение статистики по задачам за период
    /// </summary>
    Task<TaskStatistics> GetTaskStatisticsAsync(DateTime startDate, DateTime endDate, int? sectionId = null);

    /// <summary>
    /// Получение активности сотрудников за период
    /// </summary>
    Task<IEnumerable<UserActivity>> GetUserActivityAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Получение сводных данных для дашборда куратора
    /// </summary>
    Task<CuratorDashboard> GetCuratorDashboardAsync();

    /// <summary>
    /// Получение метрик для руководителя
    /// </summary>
    Task<DirectorMetrics> GetDirectorMetricsAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Экспорт отчета в файл
    /// </summary>
    Task<string> ExportReportAsync(int reportId, string format);
}

/// <summary>
/// Статистика по задачам
/// </summary>
public class TaskStatistics
{
    public int TotalTasksCreated { get; set; }
    public int TotalTasksCompleted { get; set; }
    public int TasksOnTime { get; set; }
    public int TasksOverdue { get; set; }
    public double AverageCompletionTime { get; set; }
    public Dictionary<string, int> TasksByStatus { get; set; } = new();
}

/// <summary>
/// Активность пользователя
/// </summary>
public class UserActivity
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int TasksCompleted { get; set; }
    public int TasksInProgress { get; set; }
    public int CommentsAdded { get; set; }
    public int FilesUploaded { get; set; }
}

/// <summary>
/// Дашборд для куратора
/// </summary>
public class CuratorDashboard
{
    public int TotalPublications { get; set; }
    public int PublicationsThisMonth { get; set; }
    public int ActiveTasks { get; set; }
    public double PlanCompletionPercentage { get; set; }
    public Dictionary<string, int> PublicationsBySections { get; set; } = new();
}

/// <summary>
/// Метрики для руководителя
/// </summary>
public class DirectorMetrics
{
    public TaskStatistics TaskStatistics { get; set; } = new();
    public IEnumerable<UserActivity> TopPerformers { get; set; } = new List<UserActivity>();
    public Dictionary<string, TaskStatistics> StatisticsBySections { get; set; } = new();
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
}
