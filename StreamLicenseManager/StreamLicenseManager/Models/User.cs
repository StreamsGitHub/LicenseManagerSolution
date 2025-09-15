using Microsoft.AspNetCore.Identity;

namespace StreamLicenseManager.Models
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }
        public bool IsActive { get; set; } = true;
        public string MachineId { get; set; } = Environment.MachineName;
    }
}
