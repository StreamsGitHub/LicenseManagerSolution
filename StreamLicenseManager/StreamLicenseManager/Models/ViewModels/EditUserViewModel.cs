using System.ComponentModel.DataAnnotations;

namespace StreamLicenseManager.Models.ViewModels
{
    public class EditUserViewModel
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; }

        [EmailAddress]
        [Display(Name = "Email (Read-only)")]
        public string Email { get; set; }
    }
}
