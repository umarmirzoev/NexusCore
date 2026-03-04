

public class Tag
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    // Navigation
    public ICollection<TaskTag> TaskTags { get; set; }
}