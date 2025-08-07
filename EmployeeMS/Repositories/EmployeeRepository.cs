using EmployeeMS.Data;
using EmployeeMS.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMS.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _dbContext;

        // constructor to inject the AppDbContext
        public EmployeeRepository(AppDbContext dbContext)
        {
               _dbContext = dbContext;
        }


        public async Task AddAsync(Employee employee)
        {
            await _dbContext.Employees.AddAsync(employee);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int Id)
        {
            Employee employee = await _dbContext.Employees.FindAsync(Id);
            _dbContext.Employees.Remove(employee);

            await _dbContext.SaveChangesAsync();
        } 

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _dbContext.Employees.ToListAsync();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            return await _dbContext.Employees.FindAsync(id);
        }

        public async Task UpdateAsync(Employee employee)
        {
            var existingEmployee = await _dbContext.Employees.FindAsync(employee.EmployeeId);

            if (existingEmployee != null)
            {
                existingEmployee.FirstName = employee.FirstName;
                existingEmployee.LastName = employee.LastName;
                existingEmployee.DateOfBirth = employee.DateOfBirth;
                existingEmployee.Gender = employee.Gender;
                existingEmployee.Email = employee.Email;
                existingEmployee.PhoneNumber = employee.PhoneNumber;
                existingEmployee.Address = employee.Address;
                existingEmployee.IsActive = employee.IsActive;

                // Update the record in the database
                await _dbContext.SaveChangesAsync();
            }
        }

    }
}
