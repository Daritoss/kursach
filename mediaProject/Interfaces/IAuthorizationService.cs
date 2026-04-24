using mediaProject.Enums;

namespace mediaProject.Interfaces;

/// <summary>
/// »нтерфейс сервиса авторизации и разграничени€ прав доступа
/// </summary>
public interface IAuthorizationService
{
    /// <summary>
    /// ѕроверка, имеет ли пользователь право на выполнение действи€
    /// </summary>
    Task<bool> HasPermissionAsync(int userId, string action, int? resourceId = null);

    /// <summary>
    /// ѕроверка, €вл€етс€ ли пользователь руководителем
    /// </summary>
    Task<bool> IsDirectorAsync(int userId);

    /// <summary>
    /// ѕроверка, €вл€етс€ ли пользователь продюсером рубрики
    /// </summary>
    Task<bool> IsProducerAsync(int userId, int sectionId);

    /// <summary>
    /// ѕроверка, €вл€етс€ ли пользователь редактором
    /// </summary>
    Task<bool> IsEditorAsync(int userId);

    /// <summary>
    /// ѕроверка, €вл€етс€ ли пользователь техническим администратором
    /// </summary>
    Task<bool> IsTechnicalAdminAsync(int userId);

    /// <summary>
    /// ѕроверка, €вл€етс€ ли пользователь куратором
    /// </summary>
    Task<bool> IsCuratorAsync(int userId);

    /// <summary>
    /// ѕроверка доступа к задаче
    /// </summary>
    Task<bool> CanAccessTaskAsync(int userId, int taskId);

    /// <summary>
    /// ѕроверка возможности изменени€ задачи
    /// </summary>
    Task<bool> CanModifyTaskAsync(int userId, int taskId);

    /// <summary>
    /// ѕроверка возможности назначени€ роли
    /// </summary>
    Task<bool> CanAssignRoleAsync(int userId, UserRole targetRole);

    /// <summary>
    /// ѕроверка возможности создани€ рубрики
    /// </summary>
    Task<bool> CanCreateSectionAsync(int userId);

    /// <summary>
    /// ѕроверка возможности назначени€ задачи
    /// </summary>
    Task<bool> CanAssignTaskAsync(int userId, int sectionId);
}
