
public class Milestone
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid ProjectId { get; set; }
    public DateTime DueDate { get; set; }

    public bool IsCompleted { get; set; } = false;

    // Navigation
    public Project Project { get; set; }
    public ICollection<TaskItem> Tasks { get; set; }
}