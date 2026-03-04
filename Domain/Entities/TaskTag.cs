
public class TaskTag
{
    public Guid TaskItemId { get; set; }
    public Guid TagId { get; set; }

    // Navigation
    public TaskItem TaskItem { get; set; }
    public Tag Tag { get; set; }
}