using Microsoft.AspNetCore.Mvc;
using mediaProject.DTOs;
using mediaProject.Interfaces;

namespace mediaProject.Controllers;

/// <summary>
/// Контроллер для работы с комментариями
/// </summary>
[ApiController]
[Route("api/tasks/{taskId}/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    /// <summary>
    /// Получение всех комментариев задачи
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTaskComments(int taskId)
    {
        try
        {
            var comments = await _commentService.GetTaskCommentsAsync(taskId);
            return Ok(comments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении комментариев");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Добавление комментария к задаче
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddComment(int taskId, [FromBody] AddCommentDto dto)
    {
        try
        {
            var authorId = GetCurrentUserId();
            var comment = await _commentService.AddCommentAsync(taskId, authorId, dto.Text, dto.IsRevisionRequest);
            return Ok(comment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении комментария");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Возврат задачи на доработку
    /// </summary>
    [HttpPost("return-for-revision")]
    public async Task<IActionResult> ReturnForRevision(int taskId, [FromBody] ReturnTaskDto dto)
    {
        try
        {
            var reviewerId = GetCurrentUserId();
            var success = await _commentService.ReturnTaskForRevisionAsync(taskId, reviewerId, dto.Comment);
            
            if (!success)
                return NotFound(new { error = "Задача не найдена" });

            return Ok(new { message = "Задача возвращена на доработку" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при возврате задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Удаление комментария
    /// </summary>
    [HttpDelete("{commentId}")]
    public async Task<IActionResult> DeleteComment(int taskId, int commentId)
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _commentService.DeleteCommentAsync(commentId, userId);
            
            if (!success)
                return NotFound(new { error = "Комментарий не найден" });

            return Ok(new { message = "Комментарий удален" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении комментария");
            return BadRequest(new { error = ex.Message });
        }
    }

    private int GetCurrentUserId()
    {
        if (HttpContext.Items.TryGetValue(Middleware.TokenSessionMiddleware.HttpContextUserIdKey, out var userIdObj)
            && userIdObj is int userId)
        {
            return userId;
        }

        throw new UnauthorizedAccessException("Необходима авторизация");
    }
}
