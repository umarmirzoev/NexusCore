public class CommentAttachment
{
    public Guid Id { get; set; }
    public Guid CommentId { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Comment Comment { get; set; }
}