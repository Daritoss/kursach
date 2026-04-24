namespace mediaProject.DTOs;

/// <summary>
/// DTO дл€ добавлени€ комментари€
/// </summary>
public class AddCommentDto
{
    public string Text { get; set; } = string.Empty;
    public bool IsRevisionRequest { get; set; }
}

/// <summary>
/// DTO дл€ отображени€ комментари€
/// </summary>
public class CommentDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsRevisionRequest { get; set; }
}

/// <summary>
/// DTO дл€ возврата задачи на доработку
/// </summary>
public class ReturnTaskDto
{
    public string Comment { get; set; } = string.Empty;
}
