

public class User
{
    public Guid Id { get; set; }

    public string Email { get; set; }
    public string PasswordHash { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }

    public string Role { get; set; } = "User"; // SuperAdmin / User

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; } = false;

    // Navigation
    public ICollection<Membership> Memberships { get; set; }
    public ICollection<TaskItem> AssignedTasks { get; set; }
}