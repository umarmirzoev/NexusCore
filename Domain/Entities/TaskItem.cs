

public class TaskItem
{
    public Guid Id { get; set; }

    public string Title { get; set; }
    public string Description { get; set; }

    public Guid ProjectId { get; set; }

    public Guid? AssignedToId { get; set; }

    public string Status { get; set; } = "Open"; // Open / InProgress / Done

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; } = false;
    public bool IsCompleted { get; set; } = false;

    // Navigation
    public Project Project { get; set; }
    public User AssignedTo { get; set; }
    public ICollection<Comment> Comments { get; set; }
}