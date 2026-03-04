
public class TaskLabel
{
    public Guid TaskItemId { get; set; }
    public Guid LabelId { get; set; }

    // Navigation
    public TaskItem TaskItem { get; set; }
    public Label Label { get; set; }
}