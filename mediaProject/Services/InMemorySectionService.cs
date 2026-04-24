using mediaProject.Interfaces;
using mediaProject.Models;
using mediaProject.Enums;

using TaskStatusEnum = global::mediaProject.Enums.MediaTaskStatus;

namespace mediaProject.Services;

public class InMemorySectionService : ISectionService
{
    private readonly InMemoryStore _store;

    public InMemorySectionService(InMemoryStore store)
    {
        _store = store;
        _store.SeedIfEmpty();
    }

    public Task<Section> CreateSectionAsync(string name, string description, int producerId, int createdById)
    {
        if (!_store.Users.TryGetValue(producerId, out var producer))
            throw new InvalidOperationException("Продюсер не найден");

        var section = new Section
        {
            Id = _store.NextSectionId(),
            Name = name,
            Description = description,
            ProducerId = producerId,
            Producer = producer,
            CreatedAt = DateTime.UtcNow
        };

        _store.Sections[section.Id] = section;
        return Task.FromResult(section);
    }

    public Task<Section?> GetSectionByIdAsync(int sectionId)
    {
        _store.Sections.TryGetValue(sectionId, out var section);
        return Task.FromResult(section);
    }

    public Task<IEnumerable<Section>> GetAllSectionsAsync()
    {
        return Task.FromResult<IEnumerable<Section>>(_store.Sections.Values.OrderBy(s => s.Id).ToArray());
    }

    public Task<Section?> GetSectionByProducerAsync(int producerId)
    {
        var section = _store.Sections.Values.FirstOrDefault(s => s.ProducerId == producerId);
        return Task.FromResult(section);
    }

    public Task<bool> UpdateSectionAsync(int sectionId, string? name, string? description)
    {
        if (!_store.Sections.TryGetValue(sectionId, out var section))
            return Task.FromResult(false);

        if (!string.IsNullOrWhiteSpace(name))
            section.Name = name;
        if (description != null)
            section.Description = description;

        return Task.FromResult(true);
    }

    public Task<bool> AssignProducerAsync(int sectionId, int producerId, int requestingUserId)
    {
        if (!_store.Sections.TryGetValue(sectionId, out var section))
            return Task.FromResult(false);

        if (!_store.Users.TryGetValue(producerId, out var producer))
            return Task.FromResult(false);

        // Minimal rule: only Director can reassign
        if (!_store.Users.TryGetValue(requestingUserId, out var requester) || requester.Role != UserRole.Director)
            return Task.FromResult(false);

        section.ProducerId = producerId;
        section.Producer = producer;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteSectionAsync(int sectionId, int userId)
    {
        // Minimal rule: only Director
        if (!_store.Users.TryGetValue(userId, out var requester) || requester.Role != UserRole.Director)
            return Task.FromResult(false);

        return Task.FromResult(_store.Sections.TryRemove(sectionId, out _));
    }

    public Task<Dictionary<global::mediaProject.Enums.MediaTaskStatus, int>> GetSectionProgressAsync(int sectionId)
    {
        if (!_store.Sections.TryGetValue(sectionId, out var section))
            return Task.FromResult(new Dictionary<global::mediaProject.Enums.MediaTaskStatus, int>());

        var dict = section.Tasks
            .GroupBy(t => t.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        return Task.FromResult(dict);
    }
}
