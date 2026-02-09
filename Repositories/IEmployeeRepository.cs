using CompanyApi.Models;

namespace CompanyApi.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        
        Task AddAsync(Employee employee);
    }
}