
public class Comment
{
    public Guid Id { get; set; }

    public Guid TaskItemId { get; set; }
    public Guid UserId { get; set; }

    public string Content { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public TaskItem TaskItem { get; set; }
    public User User { get; set; }
}