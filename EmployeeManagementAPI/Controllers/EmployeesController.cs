using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================================
        // GET WITH PAGINATION + SEARCH + SORTING
        // ==========================================================
        [HttpGet]
        public IActionResult GetEmployees(
            int pageNumber = 1,
            int pageSize = 5,
            string? search = null,
            string? sortBy = null,
            string? sortOrder = "asc")
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 5;

            var query = _context.Employees.AsQueryable();

            // 🔍 SEARCH (FirstName or Department)
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(e =>
                    e.FirstName.Contains(search) ||
                    e.Department.Contains(search));
            }

            // ↕ SORTING
            if (!string.IsNullOrEmpty(sortBy))
            {
                if (sortBy.ToLower() == "salary")
                {
                    query = sortOrder == "desc"
                        ? query.OrderByDescending(e => e.Salary)
                        : query.OrderBy(e => e.Salary);
                }
                else if (sortBy.ToLower() == "firstname")
                {
                    query = sortOrder == "desc"
                        ? query.OrderByDescending(e => e.FirstName)
                        : query.OrderBy(e => e.FirstName);
                }
            }

            var totalRecords = query.Count();

            var employees = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new
            {
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = employees
            });
        }

        // ==========================================================
        // GET BY ID
        // ==========================================================
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        // ==========================================================
        // CREATE EMPLOYEE
        // ==========================================================
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();

            return Ok(employee);
        }

        // ==========================================================
        // UPDATE EMPLOYEE
        // ==========================================================
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateEmployee(int id, Employee updatedEmployee)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
                return NotFound("Employee not found");

            employee.FirstName = updatedEmployee.FirstName;
            employee.LastName = updatedEmployee.LastName;
            employee.Email = updatedEmployee.Email;
            employee.Phone = updatedEmployee.Phone;
            employee.Department = updatedEmployee.Department;
            employee.Salary = updatedEmployee.Salary;
            employee.DateOfJoining = updatedEmployee.DateOfJoining;

            _context.SaveChanges();

            return Ok(employee);
        }

        // ==========================================================
        // DELETE EMPLOYEE
        // ==========================================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
                return NotFound("Employee not found");

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return Ok("Employee deleted successfully");
        }
    }
}