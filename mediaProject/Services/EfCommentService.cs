using Microsoft.EntityFrameworkCore;
using mediaProject.Data;
using mediaProject.Enums;
using mediaProject.Interfaces;
using mediaProject.Models;

namespace mediaProject.Services;

public class EfCommentService : ICommentService
{
    private readonly MediaDbContext _db;

    public EfCommentService(MediaDbContext db)
    {
        _db = db;
    }

    public async Task<TaskComment> AddCommentAsync(int taskId, int authorId, string text, bool isRevisionRequest = false)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null)
            throw new InvalidOperationException("Задача не найдена");

        var author = await _db.Users.FirstOrDefaultAsync(u => u.Id == authorId);
        if (author == null)
            throw new InvalidOperationException("Автор не найден");

        var comment = new TaskComment
        {
            TaskId = taskId,
            Task = task,
            AuthorId = authorId,
            Author = author,
            Text = text,
            CreatedAt = DateTime.UtcNow,
            IsRevisionRequest = isRevisionRequest
        };

        _db.TaskComments.Add(comment);
        await _db.SaveChangesAsync();
        return comment;
    }

    public async Task<IEnumerable<TaskComment>> GetTaskCommentsAsync(int taskId)
    {
        return await _db.TaskComments
            .Include(c => c.Author)
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<TaskComment?> GetCommentByIdAsync(int commentId)
    {
        return await _db.TaskComments
            .Include(c => c.Author)
            .FirstOrDefaultAsync(c => c.Id == commentId);
    }

    public async Task<bool> ReturnTaskForRevisionAsync(int taskId, int reviewerId, string comment)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null)
            return false;

        await AddCommentAsync(taskId, reviewerId, comment, true);
        task.Status = MediaTaskStatus.InProgress;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCommentAsync(int commentId, int userId)
    {
        var comment = await _db.TaskComments.FirstOrDefaultAsync(c => c.Id == commentId);
        if (comment == null)
            return false;

        if (comment.AuthorId != userId)
        {
            var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (requester == null || requester.Role != UserRole.Director)
                return false;
        }

        _db.TaskComments.Remove(comment);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<TaskComment>> GetCommentHistoryAsync(int taskId)
    {
        return await GetTaskCommentsAsync(taskId);
    }
}
