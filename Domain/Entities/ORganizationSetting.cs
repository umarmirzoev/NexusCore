

public class OrganizationSetting
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }

    public bool AllowGuestAccess { get; set; } = false;
    public string DefaultProjectStatus { get; set; } = "Open";

    // Navigation
    public Organization Organization { get; set; }
}