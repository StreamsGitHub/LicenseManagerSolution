using System.ComponentModel.DataAnnotations;

namespace StreamLicenseManager.Models;

public class LicenseInfo
{
    // Date
    public DateTime LicenseExpirationDate { get; set; }
    public DateTime LicenseCreationDate { get; set; }

    // Product Info
    public string MachineId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductType { get; set; }
    public string Version { get; set; }

    // Customer Info
    public int CompanyId { get; set; }
    public string CompanyName { get; set; }


    // Users
    public int NumberOfAdmins { get; set; }

    public int NumberOfUsers { get; set; }
    public int NumberOfParticipants { get; set; }

    // License Info
    public string Description { get; set; }
    public string LicenseStatus { get; set; }
    public int NumberOfQuote { get; set; }


    /// <summary>
    ///  Modify by the user to include the number of users allowed for the license.
    ///    public string NumberOfUsers { get; set; }
    ///    public string ProductType { get; set; }
    ///    public string Version { get; set; }
    /// </summary>

}

