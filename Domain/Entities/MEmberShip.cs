
public class Membership
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public Guid OrganizationId { get; set; }

    public string Role { get; set; } = "Member"; // OrgAdmin / Member

    // Navigation
    public User User { get; set; }
    public Organization Organization { get; set; }
}