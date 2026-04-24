using TaskStatusEnum = mediaProject.Enums.MediaTaskStatus;

namespace mediaProject.DTOs;

/// <summary>
/// DTO для создания задачи
/// </summary>
public class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int AssigneeId { get; set; }
    public DateTime Deadline { get; set; }
    public int SectionId { get; set; }
}

/// <summary>
/// DTO для обновления задачи
/// </summary>
public class UpdateTaskDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? Deadline { get; set; }
}

/// <summary>
/// DTO для изменения статуса задачи
/// </summary>
public class UpdateTaskStatusDto
{
    public TaskStatusEnum Status { get; set; }
}

/// <summary>
/// DTO для назначения исполнителя
/// </summary>
public class AssignTaskDto
{
    public int AssigneeId { get; set; }
}

/// <summary>
/// DTO для фильтрации задач
/// </summary>
public class TaskFilterDto
{
    public int? SectionId { get; set; }
    public int? AssigneeId { get; set; }
    public TaskStatusEnum? Status { get; set; }
}

/// <summary>
/// DTO для отображения задачи
/// </summary>
public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int AssigneeId { get; set; }
    public string AssigneeName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime Deadline { get; set; }
    public TaskStatusEnum Status { get; set; }
    public int SectionId { get; set; }
    public string SectionName { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public int AttachmentsCount { get; set; }
    public int CommentsCount { get; set; }
}

public class UpdateTaskTeamDto
{
    public int[] Directors { get; set; } = Array.Empty<int>();
    public int[] Journalists { get; set; } = Array.Empty<int>();
    public int[] Videographers { get; set; } = Array.Empty<int>();
    public int[] Designers { get; set; } = Array.Empty<int>();
    public int[] Photographers { get; set; } = Array.Empty<int>();
}

public class TaskTeamDto
{
    public int[] Directors { get; set; } = Array.Empty<int>();
    public int[] Journalists { get; set; } = Array.Empty<int>();
    public int[] Videographers { get; set; } = Array.Empty<int>();
    public int[] Designers { get; set; } = Array.Empty<int>();
    public int[] Photographers { get; set; } = Array.Empty<int>();
}
