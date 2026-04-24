using mediaProject.Models;
using TaskStatusEnum = mediaProject.Enums.MediaTaskStatus;
using TaskStatus = mediaProject.Enums.MediaTaskStatus;

namespace mediaProject.Interfaces;

/// <summary>
/// Интерфейс сервиса управления задачами
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Создание новой задачи
    /// </summary>
    Task<MediaTask> CreateTaskAsync(string title, string description, int assigneeId, DateTime deadline, int sectionId, int createdById);

    /// <summary>
    /// Получение задачи по ID
    /// </summary>
    Task<MediaTask?> GetTaskByIdAsync(int taskId);

    /// <summary>
    /// Получение всех задач
    /// </summary>
    Task<IEnumerable<MediaTask>> GetAllTasksAsync();

    /// <summary>
    /// Получение задач по рубрике
    /// </summary>
    Task<IEnumerable<MediaTask>> GetTasksBySectionAsync(int sectionId);

    /// <summary>
    /// Получение задач по исполнителю
    /// </summary>
    Task<IEnumerable<MediaTask>> GetTasksByAssigneeAsync(int assigneeId);

    /// <summary>
    /// Получение задач по статусу
    /// </summary>
    Task<IEnumerable<MediaTask>> GetTasksByStatusAsync(TaskStatusEnum status);

    /// <summary>
    /// Фильтрация задач по нескольким параметрам
    /// </summary>
    Task<IEnumerable<MediaTask>> FilterTasksAsync(int? sectionId, int? assigneeId, TaskStatusEnum? status);

    /// <summary>
    /// Изменение статуса задачи
    /// </summary>
    Task<bool> UpdateTaskStatusAsync(int taskId, TaskStatusEnum newStatus, int userId);

    /// <summary>
    /// Назначение исполнителя на задачу
    /// </summary>
    Task<bool> AssignTaskAsync(int taskId, int assigneeId, int requestingUserId);

    /// <summary>
    /// Обновление команды задачи
    /// </summary>
    Task<bool> UpdateTaskTeamAsync(int taskId, DTOs.UpdateTaskTeamDto dto, int requestingUserId);

    /// <summary>
    /// Получение команды задачи
    /// </summary>
    Task<DTOs.TaskTeamDto> GetTaskTeamAsync(int taskId);

    /// <summary>
    /// Обновление задачи
    /// </summary>
    Task<bool> UpdateTaskAsync(int taskId, string? title, string? description, DateTime? deadline);

    /// <summary>
    /// Удаление задачи
    /// </summary>
    Task<bool> DeleteTaskAsync(int taskId, int userId);

    /// <summary>
    /// Получение задач пользователя для личного кабинета
    /// </summary>
    Task<IEnumerable<MediaTask>> GetTasksForUserCabinetAsync(int userId);

    /// <summary>
    /// Получение просроченных задач
    /// </summary>
    Task<IEnumerable<MediaTask>> GetOverdueTasksAsync();

    /// <summary>
    /// Получение задач с приближающимся дедлайном (в пределах указанных часов)
    /// </summary>
    Task<IEnumerable<MediaTask>> GetTasksWithApproachingDeadlineAsync(int hoursThreshold);
}
