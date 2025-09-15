using StreamLicenseManager.Models;
using System.Threading.Tasks;

namespace StreamLicenseManager.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<SoftwareProduct> _repository;

        public ProductService(IRepository<SoftwareProduct> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SoftwareProduct>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task<SoftwareProduct> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task AddAsync(SoftwareProduct product)
        {
            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(SoftwareProduct product)
        {
            _repository.Update(product);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(SoftwareProduct product)
        {
            _repository.Remove(product);
            await _repository.SaveChangesAsync();
        }

      
    }
}
