using Microsoft.EntityFrameworkCore;
using mediaProject.Data;
using mediaProject.Enums;
using mediaProject.Interfaces;
using mediaProject.Models;

namespace mediaProject.Services;

public class EfSectionService : ISectionService
{
    private readonly MediaDbContext _db;

    public EfSectionService(MediaDbContext db)
    {
        _db = db;
    }

    public async Task<Section> CreateSectionAsync(string name, string description, int producerId, int createdById)
    {
        var producer = await _db.Users.FirstOrDefaultAsync(u => u.Id == producerId);
        if (producer == null)
            throw new InvalidOperationException("Продюсер не найден");

        var section = new Section
        {
            Name = name,
            Description = description,
            ProducerId = producerId,
            Producer = producer,
            CreatedAt = DateTime.UtcNow
        };

        _db.Sections.Add(section);
        await _db.SaveChangesAsync();
        return section;
    }

    public async Task<Section?> GetSectionByIdAsync(int sectionId)
    {
        return await _db.Sections
            .Include(s => s.Producer)
            .Include(s => s.Tasks)
            .FirstOrDefaultAsync(s => s.Id == sectionId);
    }

    public async Task<IEnumerable<Section>> GetAllSectionsAsync()
    {
        return await _db.Sections
            .Include(s => s.Producer)
            .Include(s => s.Tasks)
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<Section?> GetSectionByProducerAsync(int producerId)
    {
        return await _db.Sections.FirstOrDefaultAsync(s => s.ProducerId == producerId);
    }

    public async Task<bool> UpdateSectionAsync(int sectionId, string? name, string? description)
    {
        var section = await _db.Sections.FirstOrDefaultAsync(s => s.Id == sectionId);
        if (section == null)
            return false;

        if (!string.IsNullOrWhiteSpace(name))
            section.Name = name;
        if (description != null)
            section.Description = description;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignProducerAsync(int sectionId, int producerId, int requestingUserId)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null || requester.Role != UserRole.Director)
            return false;

        var section = await _db.Sections.FirstOrDefaultAsync(s => s.Id == sectionId);
        if (section == null)
            return false;

        var producer = await _db.Users.FirstOrDefaultAsync(u => u.Id == producerId);
        if (producer == null)
            return false;

        section.ProducerId = producerId;
        section.Producer = producer;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteSectionAsync(int sectionId, int userId)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (requester == null || requester.Role != UserRole.Director)
            return false;

        var section = await _db.Sections.FirstOrDefaultAsync(s => s.Id == sectionId);
        if (section == null)
            return false;

        _db.Sections.Remove(section);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<Dictionary<MediaTaskStatus, int>> GetSectionProgressAsync(int sectionId)
    {
        var exists = await _db.Sections.AnyAsync(s => s.Id == sectionId);
        if (!exists)
            return new Dictionary<MediaTaskStatus, int>();

        var result = await _db.Tasks
            .Where(t => t.SectionId == sectionId)
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return result.ToDictionary(x => x.Status, x => x.Count);
    }
}
