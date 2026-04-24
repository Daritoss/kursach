using mediaProject.Models;

namespace mediaProject.Interfaces;

/// <summary>
/// Интерфейс сервиса комментариев
/// </summary>
public interface ICommentService
{
    /// <summary>
    /// Добавление комментария к задаче
    /// </summary>
    Task<TaskComment> AddCommentAsync(int taskId, int authorId, string text, bool isRevisionRequest = false);

    /// <summary>
    /// Получение всех комментариев задачи
    /// </summary>
    Task<IEnumerable<TaskComment>> GetTaskCommentsAsync(int taskId);

    /// <summary>
    /// Получение комментария по ID
    /// </summary>
    Task<TaskComment?> GetCommentByIdAsync(int commentId);

    /// <summary>
    /// Возврат задачи на доработку с комментарием
    /// </summary>
    Task<bool> ReturnTaskForRevisionAsync(int taskId, int reviewerId, string comment);

    /// <summary>
    /// Удаление комментария
    /// </summary>
    Task<bool> DeleteCommentAsync(int commentId, int userId);

    /// <summary>
    /// Получение истории комментариев задачи
    /// </summary>
    Task<IEnumerable<TaskComment>> GetCommentHistoryAsync(int taskId);
}
