using System.ComponentModel.DataAnnotations;

namespace StreamLicenseManager.Models.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }
    }
}
