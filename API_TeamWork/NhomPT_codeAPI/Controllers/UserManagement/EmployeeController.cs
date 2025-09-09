using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Helpers;
using NhomPT_codeAPI.Repositories.UserManagement;
using static NhomPT_codeAPI.Repositories.UserManagement.ICustomerService;

namespace NhomPT_codeAPI.Controllers.UserManagement
{
    [Authorize(Roles = "Employee")] // Chỉ cho phép Employee truy cập
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // Chỉ cho phép nhân viên truy cập
        [HttpGet]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var response = await _employeeService.GetAllEmployeesAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var response = await _employeeService.GetEmployeeByIdAsync(id);
            return response.IsSuccess ? Ok(response) : NotFound(response.Message);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")] // Chỉ cho phép nhân viên truy cập
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDTO employeeDto)
        {
            var response = await _employeeService.CreateEmployeeAsync(employeeDto);
            return response.IsSuccess ? CreatedAtAction(nameof(GetEmployeeById), new { id = response.Data.Id }, response) : BadRequest(response.Message);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeDTO employeeDto)
        {
            var response = await _employeeService.UpdateEmployeeAsync(id, employeeDto);
            return response.IsSuccess ? NoContent() : NotFound(response.Message);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var response = await _employeeService.DeleteEmployeeAsync(id);
            return response.IsSuccess ? NoContent() : NotFound(response.Message);
        }

        [HttpGet("search")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> SearchEmployeesByName(string name)
        {
            var response = await _employeeService.SearchEmployeesByNameAsync(name);
            return Ok(response);
        }
    }
}
