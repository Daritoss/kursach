using Microsoft.AspNetCore.Mvc;
using mediaProject.DTOs;
using mediaProject.Interfaces;

namespace mediaProject.Controllers;

/// <summary>
/// Контроллер для управления рубриками
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SectionsController : ControllerBase
{
    private readonly ISectionService _sectionService;
    private readonly ILogger<SectionsController> _logger;

    public SectionsController(ISectionService sectionService, ILogger<SectionsController> logger)
    {
        _sectionService = sectionService;
        _logger = logger;
    }

    /// <summary>
    /// Создание новой рубрики
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSectionDto dto)
    {
        try
        {
            var createdById = GetCurrentUserId();
            var section = await _sectionService.CreateSectionAsync(
                dto.Name, 
                dto.Description, 
                dto.ProducerId, 
                createdById
            );

            return CreatedAtAction(nameof(GetById), new { id = section.Id }, section);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании рубрики");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение рубрики по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var section = await _sectionService.GetSectionByIdAsync(id);
            if (section == null)
                return NotFound(new { error = "Рубрика не найдена" });

            return Ok(new
            {
                section.Id,
                section.Name,
                section.Description,
                section.ProducerId,
                ProducerName = section.Producer?.FullName,
                section.CreatedAt,
                TasksCount = section.Tasks?.Count ?? 0
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении рубрики");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение всех рубрик
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var sections = await _sectionService.GetAllSectionsAsync();
            var result = sections.Select(section => new
            {
                section.Id,
                section.Name,
                section.Description,
                section.ProducerId,
                ProducerName = section.Producer?.FullName,
                section.CreatedAt,
                TasksCount = section.Tasks?.Count ?? 0
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка рубрик");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Обновление рубрики
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSectionDto dto)
    {
        try
        {
            var success = await _sectionService.UpdateSectionAsync(id, dto.Name, dto.Description);
            if (!success)
                return NotFound(new { error = "Рубрика не найдена" });

            return Ok(new { message = "Рубрика успешно обновлена" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении рубрики");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Назначение продюсера рубрики
    /// </summary>
    [HttpPost("{id}/assign-producer")]
    public async Task<IActionResult> AssignProducer(int id, [FromBody] AssignProducerDto dto)
    {
        try
        {
            var requestingUserId = GetCurrentUserId();
            var success = await _sectionService.AssignProducerAsync(id, dto.ProducerId, requestingUserId);
            
            if (!success)
                return Forbid();

            return Ok(new { message = "Продюсер назначен на рубрику" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при назначении продюсера");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение прогресса по рубрике
    /// </summary>
    [HttpGet("{id}/progress")]
    public async Task<IActionResult> GetProgress(int id)
    {
        try
        {
            var progress = await _sectionService.GetSectionProgressAsync(id);
            return Ok(progress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении прогресса рубрики");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Удаление рубрики
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _sectionService.DeleteSectionAsync(id, userId);
            
            if (!success)
                return NotFound(new { error = "Рубрика не найдена" });

            return Ok(new { message = "Рубрика удалена" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении рубрики");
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
