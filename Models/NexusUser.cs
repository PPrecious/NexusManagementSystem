using Microsoft.AspNetCore.Identity;

namespace NexusManagementSystem.Models;

public class NexusUser : IdentityUser
{
    public string DisplayName { get; set; } = "";

    public DateTime CreatedUtc { get; set; } =
        DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}