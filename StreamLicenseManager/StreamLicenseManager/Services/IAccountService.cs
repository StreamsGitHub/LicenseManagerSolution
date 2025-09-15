using Microsoft.AspNetCore.Identity;
using StreamLicenseManager.Models.ViewModels;

namespace StreamLicenseManager.Services
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterViewModel model);
        Task<LoginResult> LoginAsync(LoginViewModel model);
        Task<IdentityResult> EditUserAsync(EditUserViewModel model);
        Task<IdentityResult> ChangePasswordAsync(ChangePasswordViewModel model);
        Task<IdentityResult> ResetPasswordAsync(ResetPasswordViewModel model);
        Task<IdentityResult> ForgotPasswordAsync(string email);
        Task<IdentityResult> ConfirmEmailAsync(string email, string token);


    }
}
