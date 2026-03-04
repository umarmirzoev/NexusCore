
public class Label
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    // Navigation
    public ICollection<ProjectLabel> ProjectLabels { get; set; }
    public ICollection<TaskLabel> TaskLabels { get; set; }
}