

public class Organization
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public Guid OwnerId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; } = false;

    // Navigation
    public User Owner { get; set; }
    public ICollection<Membership> Memberships { get; set; }
    public ICollection<Project> Projects { get; set; }
}