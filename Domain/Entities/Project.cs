

public class Project
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public Guid OrganizationId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; } = false;
    public bool IsCompleted { get; set; } = false;

    // Navigation
    public Organization Organization { get; set; }
    public ICollection<TaskItem> Tasks { get; set; }
}