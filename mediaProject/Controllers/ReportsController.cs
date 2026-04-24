using Microsoft.AspNetCore.Mvc;
using mediaProject.DTOs;
using mediaProject.Interfaces;

namespace mediaProject.Controllers;

/// <summary>
/// Контроллер для работы с отчетами и аналитикой
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportService reportService, ILogger<ReportsController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    /// <summary>
    /// Создание отчета за период
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Generate([FromBody] CreateReportDto dto)
    {
        try
        {
            var createdById = GetCurrentUserId();
            var report = await _reportService.GenerateReportAsync(
                dto.StartDate, 
                dto.EndDate, 
                dto.SectionId, 
                createdById
            );

            return CreatedAtAction(nameof(GetById), new { id = report.Id }, report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании отчета");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение отчета по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var report = await _reportService.GetReportByIdAsync(id);
            if (report == null)
                return NotFound(new { error = "Отчет не найден" });

            return Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении отчета");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение всех отчетов
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var reports = await _reportService.GetAllReportsAsync();
            return Ok(reports);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка отчетов");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение статистики по задачам
    /// </summary>
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int? sectionId)
    {
        try
        {
            var statistics = await _reportService.GetTaskStatisticsAsync(startDate, endDate, sectionId);
            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении статистики");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение активности сотрудников
    /// </summary>
    [HttpGet("user-activity")]
    public async Task<IActionResult> GetUserActivity([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var activity = await _reportService.GetUserActivityAsync(startDate, endDate);
            return Ok(activity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении активности сотрудников");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение дашборда для куратора
    /// </summary>
    [HttpGet("curator-dashboard")]
    public async Task<IActionResult> GetCuratorDashboard()
    {
        try
        {
            var dashboard = await _reportService.GetCuratorDashboardAsync();
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении дашборда куратора");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение метрик для руководителя
    /// </summary>
    [HttpGet("director-metrics")]
    public async Task<IActionResult> GetDirectorMetrics([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var metrics = await _reportService.GetDirectorMetricsAsync(startDate, endDate);
            return Ok(metrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении метрик руководителя");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Экспорт отчета
    /// </summary>
    [HttpGet("{id}/export")]
    public async Task<IActionResult> Export(int id, [FromQuery] string format = "pdf")
    {
        try
        {
            var filePath = await _reportService.ExportReportAsync(id, format);
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/octet-stream", $"report_{id}.{format}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при экспорте отчета");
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
