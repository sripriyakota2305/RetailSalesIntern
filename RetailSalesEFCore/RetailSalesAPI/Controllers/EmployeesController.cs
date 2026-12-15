using Microsoft.AspNetCore.Mvc;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Services;

namespace RetailSalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _employeeService;

        public EmployeesController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET: api/Employees
        // Retrieves all employees
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllAsync();
            return Ok(employees);
        }

        // GET: api/Employees/5
        // Retrieves an employee by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        // GET: api/Employees/by-job-title/Sales%20Executive
        // Retrieves employees with one job title
        [HttpGet("by-job-title/{jobTitle}")]
        public async Task<IActionResult> GetEmployeesByJobTitle(string jobTitle)
        {
            var employees = await _employeeService.GetByJobTitleAsync(jobTitle);
            return Ok(employees);
        }

        // POST: api/Employees
        // Creates an employee
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(StgEmployee employee)
        {
            await _employeeService.AddAsync(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.EmployeeId }, employee);
        }

        // PUT: api/Employees/5
        // Replaces an employee's information
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, StgEmployee employee)
        {
            if (id != employee.EmployeeId) return BadRequest();
            if (await _employeeService.GetByIdAsync(id) == null) return NotFound();
            await _employeeService.UpdateAsync(employee);
            return NoContent();
        }

        // DELETE: api/Employees/5
        // Deletes an employee
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            if (await _employeeService.GetByIdAsync(id) == null) return NotFound();
            await _employeeService.DeleteAsync(id);
            return NoContent();
        }
    }
}
