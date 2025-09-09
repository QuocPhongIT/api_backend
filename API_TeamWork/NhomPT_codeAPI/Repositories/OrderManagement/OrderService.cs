using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace NhomPT_codeAPI.Repositories.OrderManagement
{
    public interface IOrderService
    {
        Task<List<Order>> GetListAsync();
        Task<IEnumerable<Order>> SearchAsync(Expression<Func<Order, bool>> expression, bool setDto = true);
        Task<Order> GetAsync(int id, bool useDTO = true);
        Task<Order> CreateAsync(Order entity);
        Task<Order> UpdateAsync(Order entity);
        int Delete(int id);
        Task<int> MaxIdAsync(int id);
        Task<int> MinIdAsync(int id);
        bool CheckExists(int id);
    }


    public class OrderService : IOrderService
    {
        private readonly DbWebApibt2part3Context _context;
        public OrderService(DbWebApibt2part3Context context)
        {
            _context = context;
        }
        public async Task<Order> GetAsync(int id, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Orders.FindAsync(id);
            else
            {
                var entity = await _context.Orders
                      .Include(c => c.Customer)
                      .Include(s => s.Employee)
                      .Include(c => c.OrderDetails)
                      .Include(s => s.Ship)
                      .Include(c => c.ShipaddressNavigation)
                      .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }

        public async Task<List<Order>> GetListAsync()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<IEnumerable<Order>> SearchAsync(Expression<Func<Order, bool>> expression, bool setDto = true)
        {
            if (setDto)
                return await _context.Orders.Where(expression).ToListAsync();
            else
            {
                var entityList = await _context.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.Employee)
                    .Include(o => o.OrderDetails)
                    .Include(o => o.Ship)
                    .Include(o => o.ShipaddressNavigation)
                    .Where(expression)
                    .Select(p => new Order
                    {
                        Id = p.Id,
                        CustomerId = p.CustomerId,
                        EmployeeId = p.EmployeeId,
                        OrderDatetime = p.OrderDatetime,
                        RequiredDatetime = p.RequiredDatetime,
                        ShippedDatetime = p.ShippedDatetime,
                        ShipId = p.ShipId,
                        Freight = p.Freight,
                        Shipaddress = p.Shipaddress,
                        IsDeleted = p.IsDeleted,
                        Status = p.Status,
                        Customer = p.Customer != null ? new Customer
                        {
                            Id = p.Customer.Id,
                            Companyname = p.Customer.Companyname,
                            Contactname = p.Customer.Contactname,
                            Phone = p.Customer.Phone
                        } : null,
                        Employee = p.Employee != null ? new Employee
                        {
                            Id = p.Employee.Id,
                            Lastname = p.Employee.Lastname,
                            Firstname = p.Employee.Firstname,
                            Phone = p.Employee.Phone,
                            Title = p.Employee.Title
                        } : null,
                        OrderDetails = p.OrderDetails.Select(od => new OrderDetail
                        {
                            OrderId = od.OrderId,
                            ProductId = od.ProductId,
                            Quantity = od.Quantity,
                            Unitprice = od.Unitprice,
                            Discount = od.Discount
                        }).ToList(),
                        Ship = p.Ship != null ? new Shipper
                        {
                            Id = p.Ship.Id,
                            Companyname = p.Ship.Companyname,
                            Phone = p.Ship.Phone
                        } : null,
                        ShipaddressNavigation = p.ShipaddressNavigation != null ? new Address
                        {
                            Id = p.ShipaddressNavigation.Id,
                            AddressText = p.ShipaddressNavigation.AddressText,
                            CountryId = p.ShipaddressNavigation.CountryId,
                            ProvinceId = p.ShipaddressNavigation.ProvinceId,
                            Status = p.ShipaddressNavigation.Status
                        } : null,
                    })
                    .ToListAsync();

                return entityList;
            }
        }


        public async Task<Order> CreateAsync(Order entity)
        {
            _context.Orders.Add(entity);
            if (await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Order> UpdateAsync(Order entity)
        {
            if (CheckExists(entity.Id))
            {
                _context.Entry(entity).State = EntityState.Modified;
                if (await _context.SaveChangesAsync() > 0)
                    return entity;
            }
            return null!;
        }

        public int Delete(int id)
        {
            var entity = _context.Orders.Find(id);
            if (entity != null)
            {
                _context.Remove(entity);
                if (_context.SaveChanges() > 0)
                    return 1;
            }
            return 0;
        }

        public bool CheckExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
        public async Task<int> MaxIdAsync(int id)
        {
            return await _context.Orders.MaxAsync(x => x.Id);
        }
        public async Task<int> MinIdAsync(int id)
        {
            return await _context.Orders.MinAsync(x => x.Id);
        }
    }
}
