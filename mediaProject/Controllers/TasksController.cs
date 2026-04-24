using Microsoft.AspNetCore.Mvc;
using mediaProject.DTOs;
using mediaProject.Interfaces;

namespace mediaProject.Controllers;

/// <summary>
/// Контроллер для управления задачами
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>
    /// Получение задач текущего пользователя для личного кабинета
    /// </summary>
    [HttpGet("my")]
    public async Task<IActionResult> GetMyTasks()
    {
        try
        {
            var userId = GetCurrentUserId();
            var tasks = await _taskService.GetTasksForUserCabinetAsync(userId);
            return Ok(tasks.Select(MapTask));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении задач личного кабинета");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Создание новой задачи
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        try
        {
            var createdById = GetCurrentUserId();
            var task = await _taskService.CreateTaskAsync(
                dto.Title, 
                dto.Description, 
                dto.AssigneeId, 
                dto.Deadline, 
                dto.SectionId, 
                createdById
            );

            return CreatedAtAction(nameof(GetById), new { id = task.Id }, MapTask(task));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Обновление команды задачи
    /// </summary>
    [HttpPut("{id}/team")]
    public async Task<IActionResult> UpdateTeam(int id, [FromBody] UpdateTaskTeamDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _taskService.UpdateTaskTeamAsync(id, dto, userId);
            if (!success)
                return Forbid();

            return Ok(new { message = "Команда задачи обновлена" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении команды задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение команды задачи
    /// </summary>
    [HttpGet("{id}/team")]
    public async Task<IActionResult> GetTeam(int id)
    {
        try
        {
            var team = await _taskService.GetTaskTeamAsync(id);
            return Ok(team);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении команды задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение задачи по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
                return NotFound(new { error = "Задача не найдена" });

            return Ok(MapTask(task));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение всех задач
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TaskFilterDto? filter)
    {
        try
        {
            IEnumerable<Models.MediaTask> tasks;

            if (filter != null && (filter.SectionId.HasValue || filter.AssigneeId.HasValue || filter.Status.HasValue))
            {
                tasks = await _taskService.FilterTasksAsync(filter.SectionId, filter.AssigneeId, filter.Status);
            }
            else
            {
                tasks = await _taskService.GetAllTasksAsync();
            }

            return Ok(tasks.Select(MapTask));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка задач");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение задач по рубрике
    /// </summary>
    [HttpGet("section/{sectionId}")]
    public async Task<IActionResult> GetBySection(int sectionId)
    {
        try
        {
            var tasks = await _taskService.GetTasksBySectionAsync(sectionId);
            return Ok(tasks.Select(MapTask));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении задач рубрики");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение задач по исполнителю
    /// </summary>
    [HttpGet("assignee/{assigneeId}")]
    public async Task<IActionResult> GetByAssignee(int assigneeId)
    {
        try
        {
            var tasks = await _taskService.GetTasksByAssigneeAsync(assigneeId);
            return Ok(tasks.Select(MapTask));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении задач исполнителя");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Обновление задачи
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        try
        {
            var success = await _taskService.UpdateTaskAsync(id, dto.Title, dto.Description, dto.Deadline);
            if (!success)
                return NotFound(new { error = "Задача не найдена" });

            return Ok(new { message = "Задача успешно обновлена" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Изменение статуса задачи
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _taskService.UpdateTaskStatusAsync(id, dto.Status, userId);
            
            if (!success)
                return NotFound(new { error = "Задача не найдена" });

            return Ok(new { message = "Статус задачи обновлен" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении статуса задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Назначение исполнителя на задачу
    /// </summary>
    [HttpPost("{id}/assign")]
    public async Task<IActionResult> AssignTask(int id, [FromBody] AssignTaskDto dto)
    {
        try
        {
            var requestingUserId = GetCurrentUserId();
            var success = await _taskService.AssignTaskAsync(id, dto.AssigneeId, requestingUserId);
            
            if (!success)
                return Forbid();

            return Ok(new { message = "Исполнитель назначен на задачу" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при назначении задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Удаление задачи
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _taskService.DeleteTaskAsync(id, userId);
            
            if (!success)
                return NotFound(new { error = "Задача не найдена" });

            return Ok(new { message = "Задача удалена" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении задачи");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение просроченных задач
    /// </summary>
    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue()
    {
        try
        {
            var tasks = await _taskService.GetOverdueTasksAsync();
            return Ok(tasks.Select(MapTask));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении просроченных задач");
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

    private static object MapTask(Models.MediaTask task)
    {
        return new
        {
            task.Id,
            task.Title,
            task.Description,
            task.AssigneeId,
            AssigneeName = task.Assignee?.FullName,
            task.Deadline,
            Status = task.Status.ToString(),
            task.SectionId,
            SectionName = task.Section?.Name,
            ProducerId = task.Section?.ProducerId,
            ProducerName = task.Section?.Producer?.FullName,
            task.CreatedAt,
            task.UpdatedAt
        };
    }
}
