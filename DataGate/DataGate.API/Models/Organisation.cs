using Microsoft.AspNetCore.Identity;

namespace DataGate.API.Models;
public class Organisation : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}