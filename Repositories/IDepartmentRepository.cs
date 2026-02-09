using CompanyApi.Models;

namespace CompanyApi.Repositories
{
    public interface IDepartmentRepository
    {
        Task<Department?> GetByIdAsync(int id);
    }
}