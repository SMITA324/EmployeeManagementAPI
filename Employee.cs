using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        public string? LastName { get; set; }

        [Required]
        public string Email { get; set; }

        public string? Phone { get; set; }

        public string? Department { get; set; }

        public decimal Salary { get; set; }

        public DateTime DateOfJoining { get; set; }
    }
}