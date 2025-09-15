using Microsoft.AspNetCore.Identity;
using StreamLicenseManager.Models;
using StreamLicenseManager.Models.ViewModels;

namespace StreamLicenseManager.Services
{
    public interface ILicenseGeneration
    {
        Task<RSAKeyViewModel> RSAKeyGenerator(int id);
        Task<string> CreateLicenseAsync(StreamsLicenseRecord streamsLicenserecord , SoftwareProduct product);
        Task<string> GenerateLicenseAsync(StreamsLicenseRecordViewModel streamsLicenseRecord); //,int NumberOfUsers
        Task<LicenseInfo> GetLicenseByIdAsync(int licenseId);
        Task<IEnumerable<StreamsLicenseRecord>> GetAllLicensesAsync();
        Task<IEnumerable<StreamsLicense>> GetProductLicensesAsync(int ProductId);
        Task<IEnumerable<StreamsLicense>> GetCustomertLicensesAsync(int CustomerId);
        Task<IEnumerable<StreamsLicense>> GetLicensesKesAsync(int licenseId);



        // Consider this related information:
        Task ValidateLicenseAsync(int CustomerId, int productId, DateTime expirationDate);
        Task RevokeLicenseAsync(int CustomerId, int productId);
        Task GetLicenseStatusAsync(int CustomerId, int productId);
       
        Task UpdateLicenseAsync(int licenseId, DateTime newExpirationDate);
        Task DeleteLicenseAsync(int licenseId);
        Task ExportLicenseAsync(int licenseId, string filePath);

    }
}
