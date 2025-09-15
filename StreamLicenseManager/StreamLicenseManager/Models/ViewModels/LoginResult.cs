namespace StreamLicenseManager.Models.ViewModels
{
    public class LoginResult
    {
        public bool Succeeded { get; set; }
        public string Token { get; set; }
        public string Error { get; set; }

        public static LoginResult Success(string token) => new LoginResult { Succeeded = true, Token = token };
        public static LoginResult Failed(string error) => new LoginResult { Succeeded = false, Error = error };
    }
}
