using NhomPT_codeAPI.Helpers;
using NhomPT_codeAPI.DTO;
using AutoMapper;
using NhomPT_codeAPI.Models;
using NhomPT_codeAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Linq.Expressions;

namespace NhomPT_codeAPI.Repositories.UserManagement
{

    public interface ICustomerService
    {
        Task<Responses<IEnumerable<CustomerDTO>>> GetAllCustomersAsync();
        Task<Responses<IEnumerable<CustomerDTO>>> SearchCustomersByNameAsync(string name);
        Task<Responses<CustomerDTO>> GetCustomerByIdAsync(int id);
        Task<Responses<CustomerDTO>> CreateCustomerAsync(CustomerDTO CustomerDto);
        Task<Responses<bool>> UpdateCustomerAsync(int id, CustomerDTO CustomerDto);
        Task<Responses<bool>> DeleteCustomerAsync(int id);
        Task<Responses<CustomerDTO>> GetCustomerByEmailAsync(string email);
        Task<bool> AnyAsync(Expression<Func<Customer, bool>> predicate);
        public class CustomerService : ICustomerService
        {
            private readonly DbWebApibt2part3Context _context;
            private readonly IMapper _mapper;

            public CustomerService(DbWebApibt2part3Context context, IMapper mapper)
            {
                _context = context;
                _mapper = mapper;
            }

            public async Task<Responses<IEnumerable<CustomerDTO>>> GetAllCustomersAsync()
            {
                var Customers = await _context.Customers
                    .Where(e => !e.IsDeleted)
                    .ToListAsync();

                var CustomerDtos = _mapper.Map<IEnumerable<CustomerDTO>>(Customers);

                return new Responses<IEnumerable<CustomerDTO>>
                {
                    IsSuccess = true,
                    Message = "Lấy danh sách nhân viên thành công.",
                    Data = CustomerDtos,
                    TotalRecords = Customers.Count()
                };
            }

            public async Task<Responses<CustomerDTO>> GetCustomerByEmailAsync(string email)
            {
                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Email == email && !c.IsDeleted);

                if (customer == null)
                {
                    return new Responses<CustomerDTO>
                    {
                        IsSuccess = false,
                        Message = "Không tìm thấy khách hàng.",
                        Data = null
                    };
                }

                var customerDto = new CustomerDTO
                {
                    Id = customer.Id,
                    Code = customer.Code,
                    Companyname = customer.Companyname,
                    Contactname = customer.Contactname,
                    Contacttitle = customer.Contacttitle,
                    Phone = customer.Phone,
                    Email = customer.Email,
                    Status = customer.Status,
                    AddressId = customer.AddressId,
                    IsDeleted = customer.IsDeleted
                };

                return new Responses<CustomerDTO>
                {
                    IsSuccess = true,
                    Message = "Tìm thấy khách hàng.",
                    Data = customerDto
                };
            }
            public async Task<Responses<CustomerDTO>> GetCustomerByIdAsync(int id)
            {
                var Customer = await _context.Customers.FindAsync(id);
                if (Customer == null || Customer.IsDeleted)
                {
                    return new Responses<CustomerDTO>
                    {
                        IsSuccess = false,
                        Message = "Không tìm thấy nhân viên.",
                        Data = null
                    };
                }

                var CustomerDto = _mapper.Map<CustomerDTO>(Customer);
                return new Responses<CustomerDTO>
                {
                    IsSuccess = true,
                    Message = "Lấy thông tin nhân viên thành công.",
                    Data = CustomerDto
                };
            }

            public async Task<Responses<CustomerDTO>> CreateCustomerAsync(CustomerDTO CustomerDto)
            {
                var Customer = _mapper.Map<Customer>(CustomerDto);
                Customer.IsDeleted = false; // Đánh dấu nhân viên không bị xóa
                await _context.Customers.AddAsync(Customer);
                await _context.SaveChangesAsync();
                var maxId = await _context.Customers.MaxAsync(e => e.Id);
                Customer.Id = maxId + 1;
                return new Responses<CustomerDTO>
                {
                    IsSuccess = true,
                    Message = "Thêm nhân viên thành công.",
                    Data = _mapper.Map<CustomerDTO>(Customer)
                };
            }

            public async Task<Responses<bool>> UpdateCustomerAsync(int id, CustomerDTO CustomerDto)
            {
                var Customer = await _context.Customers.FindAsync(id);
                if (Customer == null || Customer.IsDeleted)
                {
                    return new Responses<bool>
                    {
                        IsSuccess = false,
                        Message = "Không tìm thấy nhân viên để cập nhật.",
                        Data = false
                    };
                }

                // Cập nhật thông tin nhân viên
                _mapper.Map(CustomerDto, Customer);
                await _context.SaveChangesAsync();

                return new Responses<bool>
                {
                    IsSuccess = true,
                    Message = "Cập nhật nhân viên thành công.",
                    Data = true
                };
            }

            public async Task<Responses<bool>> DeleteCustomerAsync(int id)
            {
                var Customer = await _context.Customers.FindAsync(id);
                if (Customer == null)
                {
                    return new Responses<bool>
                    {
                        IsSuccess = false,
                        Message = "Không tìm thấy nhân viên để xóa.",
                        Data = false
                    };
                }

                // Đánh dấu nhân viên là đã bị xóa
                Customer.IsDeleted = true;
                await _context.SaveChangesAsync();

                return new Responses<bool>
                {
                    IsSuccess = true,
                    Message = "Xóa nhân viên thành công.",
                    Data = true
                };
            }

            public async Task<Responses<IEnumerable<CustomerDTO>>> SearchCustomersByNameAsync(string name)
            {
                var Customers = await _context.Customers
                    .Where(e => (e.Companyname.Contains(name) || e.Code.Contains(name)) && !e.IsDeleted)
                    .ToListAsync();

                var CustomerDtos = _mapper.Map<IEnumerable<CustomerDTO>>(Customers);

                return new Responses<IEnumerable<CustomerDTO>>
                {
                    IsSuccess = true,
                    Message = "Tìm kiếm thành công.",
                    Data = CustomerDtos,
                    TotalRecords = Customers.Count()
                };
            }
            public async Task<bool> AnyAsync(Expression<Func<Customer, bool>> predicate)
            {
                return await _context.Customers.AnyAsync(predicate);
            }
        }
    }
}
