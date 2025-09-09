using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Helpers;
using NhomPT_codeAPI.Repositories.UserManagement;
using static NhomPT_codeAPI.Repositories.UserManagement.ICustomerService;

namespace NhomPT_codeAPI.Controllers.UserManagement
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;


        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // Nhân viên có quyền xem tất cả khách hàng
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var response = await _customerService.GetAllCustomersAsync();
            if (!response.IsSuccess)
            {
                return BadRequest(response.Message);
            }
            return Ok(response.Data);
        }
        // Tất cả người dùng có thể xem thông tin cá nhân của chính họ
        [HttpGet("{id}")]
        [Authorize] // Cho phép cả Employee và Customer
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var response = await _customerService.GetCustomerByIdAsync(id);
            return response.IsSuccess ? Ok(response) : NotFound(response.Message);
        }

        // Khách hàng có thể cập nhật thông tin của chính họ
        [HttpPut("{id}")]
        [Authorize] // Cho phép cả Employee và Customer
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerDTO customerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _customerService.UpdateCustomerAsync(id, customerDto);
            return response.IsSuccess ? NoContent() : NotFound(response.Message);
        }

        // Nhân viên có quyền tạo khách hàng
        [HttpPost]

        public async Task<IActionResult> CreateCustomer([FromBody] CustomerDTO customerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _customerService.CreateCustomerAsync(customerDto);
            return response.IsSuccess
                ? CreatedAtAction(nameof(GetCustomerById), new { id = response.Data.Id }, response)
                : BadRequest(response.Message);
        }

        // Nhân viên có quyền xóa khách hàng
        [HttpDelete("{id}")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var response = await _customerService.DeleteCustomerAsync(id);
            return response.IsSuccess ? NoContent() : NotFound(response.Message);
        }

        // Khách hàng có thể tìm kiếm thông tin của chính họ
        [HttpGet("search")]
        [Authorize] // Cho phép cả Employee và Customer
        public async Task<IActionResult> SearchCustomers([FromQuery] string name)
        {
            var response = await _customerService.SearchCustomersByNameAsync(name);
            return response.IsSuccess ? Ok(response) : BadRequest(response.Message);
        }

        // Khách hàng có thể tìm kiếm thông tin của chính họ qua email
        [HttpGet("email/{email}")]

        public async Task<IActionResult> GetCustomerByEmail(string email) 
        {
            var response = await _customerService.GetCustomerByEmailAsync(email);
            return response.IsSuccess ? Ok(response) : NotFound(response.Message);
        }
    }
}
