using mediaProject.Models;

namespace mediaProject.Interfaces;

/// <summary>
/// Интерфейс сервиса администрирования системы
/// </summary>
public interface IAdminService
{
    /// <summary>
    /// Получение всех логов системы
    /// </summary>
    Task<IEnumerable<SystemLog>> GetSystemLogsAsync(DateTime? startDate = null, DateTime? endDate = null);

    /// <summary>
    /// Получение логов по пользователю
    /// </summary>
    Task<IEnumerable<SystemLog>> GetUserLogsAsync(int userId);

    /// <summary>
    /// Создание записи в логе
    /// </summary>
    Task LogActionAsync(int? userId, string action, string description, string ipAddress);

    /// <summary>
    /// Очистка старых логов (старше указанного количества дней)
    /// </summary>
    Task<int> CleanOldLogsAsync(int daysToKeep);

    /// <summary>
    /// Получение статистики использования системы
    /// </summary>
    Task<SystemUsageStatistics> GetSystemUsageStatisticsAsync();

    /// <summary>
    /// Проверка неактивных сессий и их завершение (старше 30 минут)
    /// </summary>
    Task<int> CleanupInactiveSessionsAsync();

    /// <summary>
    /// Резервное копирование данных
    /// </summary>
    Task<bool> CreateBackupAsync();

    /// <summary>
    /// Восстановление данных из резервной копии
    /// </summary>
    Task<bool> RestoreBackupAsync(string backupPath);
}

/// <summary>
/// Статистика использования системы
/// </summary>
public class SystemUsageStatistics
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalTasks { get; set; }
    public int TotalSections { get; set; }
    public int ActiveSessions { get; set; }
    public long TotalStorageUsed { get; set; }
    public DateTime LastBackupDate { get; set; }
}
