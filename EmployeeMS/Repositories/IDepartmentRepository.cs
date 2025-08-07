using EmployeeMS.Models;

namespace EmployeeMS.Repositories
{
    public interface IDepartmentRepository
    {
        Task<Department> GeByIdAsync(int id);

        Task<List<Department>> GetAllAsync();

        Task AddAsync(Department department);

        Task UpdateAsync(Department department);

        Task DeleteAsync(int Id);
    }
}
