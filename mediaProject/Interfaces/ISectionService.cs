using mediaProject.Models;
using TaskStatusEnum = mediaProject.Enums.MediaTaskStatus;
using TaskStatus = mediaProject.Enums.MediaTaskStatus;

namespace mediaProject.Interfaces;

/// <summary>
/// Интерфейс сервиса управления рубриками
/// </summary>
public interface ISectionService
{
    /// <summary>
    /// Создание новой рубрики с назначением продюсера
    /// </summary>
    Task<Section> CreateSectionAsync(string name, string description, int producerId, int createdById);

    /// <summary>
    /// Получение рубрики по ID
    /// </summary>
    Task<Section?> GetSectionByIdAsync(int sectionId);

    /// <summary>
    /// Получение всех рубрик
    /// </summary>
    Task<IEnumerable<Section>> GetAllSectionsAsync();

    /// <summary>
    /// Получение рубрики по продюсеру
    /// </summary>
    Task<Section?> GetSectionByProducerAsync(int producerId);

    /// <summary>
    /// Обновление информации о рубрике
    /// </summary>
    Task<bool> UpdateSectionAsync(int sectionId, string? name, string? description);

    /// <summary>
    /// Назначение нового продюсера рубрики (только для Руководителя)
    /// </summary>
    Task<bool> AssignProducerAsync(int sectionId, int producerId, int requestingUserId);

    /// <summary>
    /// Удаление рубрики
    /// </summary>
    Task<bool> DeleteSectionAsync(int sectionId, int userId);

    /// <summary>
    /// Получение прогресса по рубрике (количество задач по статусам)
    /// </summary>
    Task<Dictionary<TaskStatusEnum, int>> GetSectionProgressAsync(int sectionId);
}
