using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using StreamLicenseManager.Models; // Replace with actual namespace

using Microsoft.EntityFrameworkCore;

using StreamLicenseManager.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class SubScriptionController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SubScriptionController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("GetLicenseByKey")]
    public async Task<IActionResult> GetLicenseByKey(string id)
    {
        var license = await _context.StreamsLicenseRecord.FirstOrDefaultAsync(l => l.LicenseKey == id);

        if (license == null)
            return NotFound("Invalid license key.");

        if (!System.IO.File.Exists(license.LicenseFilePath)) // Ensure System.IO.File is used
            return NotFound("License file not found on server.");

        var fileBytes = await System.IO.File.ReadAllBytesAsync(license.LicenseFilePath); // Ensure System.IO.File is used
        var base64File = Convert.ToBase64String(fileBytes);
        var fileName = Path.GetFileName(license.LicenseFilePath);

        var result = new
        {
            LicenseKey = license.LicenseKey,
            AllowedUsers = license.NumberOfUsers,
            AllowedAdmins = license.NumberOfAdmins,
            ExpirationDate = license.LicenseExpirationDate,
            LicenseFileName = fileName,
            LicenseFileContentBase64 = base64File
        };

        return Ok(result); // Correctly return the result as JSON
    }

    [HttpPost("LicenseInfo")]
    public async Task<IActionResult> LicenseInfo([FromQuery] string id)
    {
        try
        {
            var streamsLicense = await _context.StreamsLicenseRecord
                .Where(f => f.LicenseKey == id)
                .FirstOrDefaultAsync();

            if (streamsLicense == null)
                return NotFound("License record not found.");

            if (!System.IO.File.Exists(streamsLicense.LicenseFilePath))
                return NotFound("License file not found.");

            var licenseText = System.IO.File.ReadAllText(streamsLicense.LicenseFilePath);
            var json = JsonSerializer.Deserialize<Dictionary<string, string>>(licenseText);

            if (!json.ContainsKey("LicenseData"))
                return BadRequest("Invalid license file format.");

            var encrypted = json["LicenseData"];
            var license = EncryptionHelper.Decrypt<LicenseInfo>(encrypted);

            return Ok(license); // JSON output of LicenseInfo
        }
        catch (Exception ex)
        {
            return BadRequest($"Error: {ex.Message}");
        }
      
    }

   

}
