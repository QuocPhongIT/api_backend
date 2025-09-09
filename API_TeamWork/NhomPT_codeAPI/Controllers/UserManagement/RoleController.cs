using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhomPT_codeAPI.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NhomPT_codeAPI.Controllers.UserManagement
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly DbWebApibt2part3Context _dbContext;

        public RoleController(DbWebApibt2part3Context dbContext)
        {
            _dbContext = dbContext; // Inject DbContext thông qua Dependency Injection
        }

        [HttpGet]
        public async Task<IActionResult> GetRoleById(int accountId)
        {
            try
            {
                // Truy vấn vai trò dựa trên AccountId
                var role = await _dbContext.Roles
                    .Where(r => r.AccountId == accountId) // Điều kiện lọc
                    .Select(r => new
                    {
                        r.Id,
                        r.Name,
                        r.Notes,
                        r.Status
                    })
                    .FirstOrDefaultAsync(); // Lấy phần tử đầu tiên (nếu có)

                if (role == null)
                {
                    return NotFound(new { Message = "Role not found" }); // Trả về HTTP 404 nếu không tìm thấy
                }

                return Ok(role); // Trả về HTTP 200 với dữ liệu
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = $"Internal server error: {ex.Message}" }); // Xử lý lỗi server
            }
        }
    }
}
