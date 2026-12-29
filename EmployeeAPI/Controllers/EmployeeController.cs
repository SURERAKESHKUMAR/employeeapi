using Microsoft.AspNetCore.Mvc;
using EmployeeAPI.Models;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = new List<Employee>
            {
                new Employee
                {
                    Id = 1,
                    Name = "Rakesh",
                    Department = "DevOps"
                },
                new Employee
                {
                    Id = 2,
                    Name = "John",
                    Department = "Cloud"
                }
            };

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            var employee = new List<Employee>
            {
                new Employee { Id = 1, Name = "Rakesh", Department = "DevOps" },
                new Employee { Id = 2, Name = "John", Department = "Cloud" }
            }.FirstOrDefault(e => e.Id == id);

            return employee == null ? NotFound() : Ok(employee);
        }
    }
}
