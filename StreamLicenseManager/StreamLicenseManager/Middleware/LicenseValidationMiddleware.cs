using Microsoft.AspNetCore.Http;
using StreamLicenseManager.Models;
using System.Text.Json;

public class LicenseValidationMiddleware
{
    private readonly RequestDelegate _next;

    public LicenseValidationMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            var licenseText = File.ReadAllText("license.lic");
            var obj = JsonSerializer.Deserialize<Dictionary<string, string>>(licenseText)!;
            var licenseData = obj["LicenseData"];
            var signature = obj["Signature"];
            var publicKey = File.ReadAllText("rsa_public.xml");

            var license = EncryptionHelper.Decrypt<LicenseInfo>(licenseData);
            var json = JsonSerializer.Serialize(license);

            var valid = SignatureHelper.Verify(json, signature, publicKey)
                        && license.LicenseExpirationDate > DateTime.UtcNow
                        && license.MachineId == Environment.MachineName;

            if (!valid)
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Invalid license.");
                return;
            }

            await _next(context);
        }
        catch
        {
            context.Response.StatusCode = 403;
            await context.Response.WriteAsync("License error.");
        }
    }
}