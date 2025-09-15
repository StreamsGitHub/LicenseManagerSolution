
using StreamLicenseManager.Models;
using System.Text.Json;

namespace StreamLicenseManager.Services;

public class LicenseGenerator
{
    public LicenseGenerator()
    {

        var license = new LicenseInfo
        {
           // LicensedTo = "Your Company",
            LicenseExpirationDate = DateTime.UtcNow.AddYears(1),
            MachineId = Environment.MachineName
        };

        var json = JsonSerializer.Serialize(license);
        var encrypted = EncryptionHelper.Encrypt(license);
        var privateKey = File.ReadAllText("rsa_private.xml"); //rsa_private
        var signature = SignatureHelper.Sign(json, privateKey);

        var licenseObject = new
        {
            LicenseData = encrypted,
            Signature = signature
        };

        File.WriteAllText("license.lic", JsonSerializer.Serialize(licenseObject));
        Console.WriteLine("License created.");
    }
}
