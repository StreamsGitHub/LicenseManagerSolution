using StreamLicenseManager.Models;

namespace StreamLicenseManager.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _repository;

        public CustomerService(IRepository<Customer> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task<Customer> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task AddAsync(Customer customer)
        {
            await _repository.AddAsync(customer);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            _repository.Update(customer);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Customer customer)
        {
            _repository.Remove(customer);
            await _repository.SaveChangesAsync();

        }

        //public async Task saveAsync()
        //{
        //    await _repository.SaveChangesAsync();
        //}
    }
}
