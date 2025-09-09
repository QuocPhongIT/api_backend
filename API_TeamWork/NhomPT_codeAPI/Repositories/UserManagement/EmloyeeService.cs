using NhomPT_codeAPI.Helpers;
using NhomPT_codeAPI.DTO;
using AutoMapper;
using NhomPT_codeAPI.Models;
using NhomPT_codeAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace NhomPT_codeAPI.Repositories.UserManagement
{
    public interface IEmployeeService
    {
        Task<Responses<IEnumerable<EmployeeDTO>>> GetAllEmployeesAsync();
        Task<Responses<IEnumerable<EmployeeDTO>>> SearchEmployeesByNameAsync(string name);
        Task<Responses<EmployeeDTO>> GetEmployeeByIdAsync(int id);
        Task<Responses<EmployeeDTO>> CreateEmployeeAsync(EmployeeDTO employeeDto);
        Task<Responses<bool>> UpdateEmployeeAsync(int id, EmployeeDTO employeeDto);
        Task<Responses<bool>> DeleteEmployeeAsync(int id);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly DbWebApibt2part3Context _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EmployeeService(DbWebApibt2part3Context context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Responses<IEnumerable<EmployeeDTO>>> GetAllEmployeesAsync()
        {
            var claimsIdentity = _httpContextAccessor.HttpContext?.User.Identity as ClaimsIdentity;
            var userRole = claimsIdentity?.FindFirst(ClaimTypes.Role)?.Value;

            // Kiểm tra vai trò
            if (userRole != "Employee")
            {
                return new Responses<IEnumerable<EmployeeDTO>>
                {
                    IsSuccess = false,
                    Message = "Bạn không có quyền truy cập danh sách nhân viên.",
                    Data = null
                };
            }

            var employees = await _context.Employees
                .Where(e => !e.IsDeleted)
                .ToListAsync();

            var employeeDtos = _mapper.Map<IEnumerable<EmployeeDTO>>(employees);

            return new Responses<IEnumerable<EmployeeDTO>>
            {
                IsSuccess = true,
                Message = "Lấy danh sách nhân viên thành công.",
                Data = employeeDtos,
                TotalRecords = employees.Count()
            };
        }

        public async Task<Responses<EmployeeDTO>> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null || employee.IsDeleted)
            {
                return new Responses<EmployeeDTO>
                {
                    IsSuccess = false,
                    Message = "Không tìm thấy nhân viên.",
                    Data = null
                };
            }

            var employeeDto = _mapper.Map<EmployeeDTO>(employee);
            return new Responses<EmployeeDTO>
            {
                IsSuccess = true,
                Message = "Lấy thông tin nhân viên thành công.",
                Data = employeeDto
            };
        }

        public async Task<Responses<EmployeeDTO>> CreateEmployeeAsync(EmployeeDTO employeeDto)
        {
            var claimsIdentity = _httpContextAccessor.HttpContext?.User.Identity as ClaimsIdentity;
            var userRole = claimsIdentity?.FindFirst(ClaimTypes.Role)?.Value;

            // Kiểm tra vai trò
            if (userRole != "Employee")
            {
                return new Responses<EmployeeDTO>
                {
                    IsSuccess = false,
                    Message = "Bạn không có quyền tạo nhân viên.",
                    Data = null
                };
            }

            var employee = _mapper.Map<Employee>(employeeDto);
            employee.IsDeleted = false;

            // Lấy giá trị MaxId hiện tại
            var maxId = await _context.Employees.MaxAsync(e => (int?)e.Id) ?? 0; // Nếu không có bản ghi nào, khởi tạo là 0
            employee.Id = maxId + 1; // Gán ID mới dựa trên MaxId

            // Thêm nhân viên vào DbSet
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var resultDto = _mapper.Map<EmployeeDTO>(employee);

            return new Responses<EmployeeDTO>
            {
                IsSuccess = true,
                Message = "Thêm nhân viên thành công",
                Data = resultDto
            };
        }

        public async Task<Responses<bool>> UpdateEmployeeAsync(int id, EmployeeDTO employeeDto)
        {
            var claimsIdentity = _httpContextAccessor.HttpContext?.User.Identity as ClaimsIdentity;
            var userRole = claimsIdentity?.FindFirst(ClaimTypes.Role)?.Value;

            // Kiểm tra vai trò
            if (userRole != "Employee")
            {
                return new Responses<bool>
                {
                    IsSuccess = false,
                    Message = "Bạn không có quyền cập nhật nhân viên.",
                    Data = false
                };
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null || employee.IsDeleted)
            {
                return new Responses<bool>
                {
                    IsSuccess = false,
                    Message = "Không tìm thấy nhân viên để cập nhật.",
                    Data = false
                };
            }

            // Cập nhật thông tin nhân viên
            _mapper.Map(employeeDto, employee);
            await _context.SaveChangesAsync();

            return new Responses<bool>
            {
                IsSuccess = true,
                Message = "Cập nhật nhân viên thành công.",
                Data = true
            };
        }

        public async Task<Responses<bool>> DeleteEmployeeAsync(int id)
        {
            var claimsIdentity = _httpContextAccessor.HttpContext?.User.Identity as ClaimsIdentity;
            var userRole = claimsIdentity?.FindFirst(ClaimTypes.Role)?.Value;

            // Kiểm tra vai trò
            if (userRole != "Employee")
            {
                return new Responses<bool>
                {
                    IsSuccess = false,
                    Message = "Bạn không có quyền xóa nhân viên.",
                    Data = false
                };
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return new Responses<bool>
                {
                    IsSuccess = false,
                    Message = "Không tìm thấy nhân viên để xóa.",
                    Data = false
                };
            }

            // Đánh dấu nhân viên là đã bị xóa
            employee.IsDeleted = true;
            await _context.SaveChangesAsync();

            return new Responses<bool>
            {
                IsSuccess = true,
                Message = "Xóa nhân viên thành công.",
                Data = true
            };
        }

        public async Task<Responses<IEnumerable<EmployeeDTO>>> SearchEmployeesByNameAsync(string name)
        {
            var claimsIdentity = _httpContextAccessor.HttpContext?.User.Identity as ClaimsIdentity;
            var userRole = claimsIdentity?.FindFirst(ClaimTypes.Role)?.Value;

            // Kiểm tra vai trò
            if (userRole != "Employee")
            {
                return new Responses<IEnumerable<EmployeeDTO>>
                {
                    IsSuccess = false,
                    Message = "Bạn không có quyền tìm kiếm nhân viên.",
                    Data = null
                };
            }

            var employees = await _context.Employees
                .Where(e => (e.Firstname.Contains(name) || e.Lastname.Contains(name)) && !e.IsDeleted)
                .ToListAsync();

            var employeeDtos = _mapper.Map<IEnumerable<EmployeeDTO>>(employees);

            return new Responses<IEnumerable<EmployeeDTO>>
            {
                IsSuccess = true,
                Message = "Tìm kiếm thành công.",
                Data = employeeDtos,
                TotalRecords = employees.Count()
            };
        }
    }
}
