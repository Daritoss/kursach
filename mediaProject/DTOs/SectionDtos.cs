namespace mediaProject.DTOs;

/// <summary>
/// DTO для создания рубрики
/// </summary>
public class CreateSectionDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ProducerId { get; set; }
}

/// <summary>
/// DTO для обновления рубрики
/// </summary>
public class UpdateSectionDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// DTO для назначения продюсера
/// </summary>
public class AssignProducerDto
{
    public int ProducerId { get; set; }
}

/// <summary>
/// DTO для отображения рубрики
/// </summary>
public class SectionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ProducerId { get; set; }
    public string ProducerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
}
