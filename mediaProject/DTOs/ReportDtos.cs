namespace mediaProject.DTOs;

/// <summary>
/// DTO для создания отчета
/// </summary>
public class CreateReportDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? SectionId { get; set; }
}

/// <summary>
/// DTO для отображения отчета
/// </summary>
public class ReportDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? SectionId { get; set; }
    public string? SectionName { get; set; }
    public int TasksCreated { get; set; }
    public int TasksCompleted { get; set; }
    public int TasksOnTime { get; set; }
    public int TasksOverdue { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
}
