using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Repositories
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
        private readonly ApiteachingContext _context;        
        public OrderService(ApiteachingContext context)
        {
            _context = context;            
        }
        public async Task<Order> GetAsync(int id, bool useDTO = true)
        {
            if(useDTO)
                return await _context.Orders.FindAsync(id);
            else
            {
                var entity = await _context.Orders
                      .Include(c => c.Customer)
                      .Include(s => s.Ship)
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
            {
                // Nếu setDto là true, chỉ cần trả về danh sách Order
                return await _context.Orders.Where(expression).ToListAsync();
            }
            else
            {
                // Nếu setDto là false, trả về danh sách Order với dữ liệu bao gồm Customer và Shipper
                var entityList = await _context.Orders
                    .Include(c => c.Customer)
                    .Include(s => s.Ship)
                    .Where(expression)
                    .Select(p => new Order
                    {
                        Id = p.Id,
                        CustomerId = p.CustomerId,
                        EmployeeId = p.EmployeeId,
                        OrderDate = p.OrderDate,
                        ShippedDate = p.ShippedDate,
                        RequiredDate = p.RequiredDate,
                        ShipId = p.ShipId,
                        Freight = p.Freight,
                        ShipAddress = p.ShipAddress,
                        Status = p.Status,

                        // Ánh xạ Customer
                        Customer = p.Customer != null ? new Customer
                        {
                            Id = p.Customer.Id,
                            CompanyName = p.Customer.CompanyName,
                            Status = p.Customer.Status,
                            Account = null // Ngăn chặn truy vấn ngược
                        } : null,

                        // Ánh xạ Shipper
                        Ship = p.Ship != null ? new Shipper
                        {
                            Id = p.Ship.Id,
                            CompanyName = p.Ship.CompanyName,
                            Phone = p.Ship.Phone,
                            Status = p.Ship.Status,
                            Orders = null // Ngăn chặn truy vấn ngược
                        } : null,
                    })
                    .ToListAsync();

                return entityList;
            }
        }




        public async Task<Order> CreateAsync(Order entity)
        {
            _context.Orders.Add(entity);
            if( await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Order> UpdateAsync(Order entity)
        {
            if (CheckExists(entity.Id))
            {
                _context.Entry(entity).State = EntityState.Modified;
                if ( await _context.SaveChangesAsync() > 0 )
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
