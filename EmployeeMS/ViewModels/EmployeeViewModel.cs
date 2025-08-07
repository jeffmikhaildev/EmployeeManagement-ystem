using EmployeeMS.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeMS.ViewModels
{
    public class EmployeeViewModel
    {
        public int EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public bool IsActive { get; set; }

        // Navigation property for Department

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } // reference navigation property
    }
}
