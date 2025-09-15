using StreamLicenseManager.Models;
namespace StreamLicenseManager.Services;

public interface IProductService
{
    Task<IEnumerable<SoftwareProduct>> GetAllAsync();
    Task<SoftwareProduct> GetByIdAsync(int id);
    Task AddAsync(SoftwareProduct product);
    Task UpdateAsync(SoftwareProduct product);
    Task DeleteAsync(SoftwareProduct product);

}
