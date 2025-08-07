using EmployeeMS.Data;
using EmployeeMS.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMS.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _dbContext;

        // constructor to inject the AppDbContext
        public DepartmentRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task AddAsync(Department department)
        {
            await _dbContext.Departments.AddAsync(department);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int Id)
        {
            Department department = await _dbContext.Departments.FindAsync(Id);
            _dbContext.Departments.Remove(department);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<Department> GeByIdAsync(int id)
        {
            return await _dbContext.Departments.FindAsync(id);
        }

        public async Task<List<Department>> GetAllAsync()
        {
            return await _dbContext.Departments.ToListAsync();
        }

        public async Task UpdateAsync(Department department)
        {
            var existingDepartment = await _dbContext.Departments.FindAsync(department.DepartmentId);

            if (existingDepartment != null)
            {
                existingDepartment.DepartmentName = department.DepartmentName;
               

                // Update the record in the database
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
