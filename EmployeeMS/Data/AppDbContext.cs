using EmployeeMS.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMS.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor to pass options to the base DbContext class
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet properties for each model
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
       

    }
}
