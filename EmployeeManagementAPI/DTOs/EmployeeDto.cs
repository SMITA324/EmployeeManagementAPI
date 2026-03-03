using EmployeeManagementAPI.DTOs;
namespace EmployeeManagementAPI.DTOs
{
    public class EmployeeDto
    {
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public DateTime DateOfJoining { get; set; }
    }
}