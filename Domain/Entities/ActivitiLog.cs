

public class ActivityLog
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Action { get; set; }
    public string EntityName { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; }
}