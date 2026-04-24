namespace mediaProject.DTOs;

/// <summary>
/// DTO для загрузки файла
/// </summary>
public class UploadFileDto
{
    public int TaskId { get; set; }
    public IFormFile File { get; set; } = null!;
}

/// <summary>
/// DTO для отображения прикрепленного файла
/// </summary>
public class AttachmentDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public int UploadedById { get; set; }
    public string UploadedByName { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public int Version { get; set; }
}
