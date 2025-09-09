using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Repositories
{
    public interface IOrderDetailService
    {
        Task<List<OrderDetail>> GetListAsync();
        Task<IEnumerable<OrderDetail>> SearchAsync(Expression<Func<OrderDetail, bool>> expression, bool setDto = true);
        Task<OrderDetail> GetAsync(int orderId, int productId, bool useDTO = true);
        Task<OrderDetail> CreateAsync(OrderDetail entity);
        Task<OrderDetail> UpdateAsync(OrderDetail entity);
        int Delete(int orderId, int productId);
        Task<int> MaxIdAsync(int id);
        Task<int> MinIdAsync(int id);
        bool CheckExists(int id);
    }


    public class OrderDetailService : IOrderDetailService
    {
        private readonly ApiteachingContext _context;        
        public OrderDetailService(ApiteachingContext context)
        {
            _context = context;            
        }
        public async Task<OrderDetail> GetAsync(int orderId, int productId, bool useDTO = true)
        {
            if (useDTO)
            {
                // Tìm bằng composite key (orderId, productId)
                return await _context.OrderDetails.FindAsync(orderId, productId);
            }
            else
            {
                // Tìm theo composite key và bao gồm các bảng liên quan (Product và Order)
                var entity = await _context.OrderDetails
                    .Include(c => c.Product)
                    .Include(s => s.Order)
                    .FirstOrDefaultAsync(a => a.OrderId == orderId && a.ProductId == productId);

                return entity!;
            }
        }


        public async Task<List<OrderDetail>> GetListAsync()
        {
            return await _context.OrderDetails.ToListAsync();            
        }

        public async Task<IEnumerable<OrderDetail>> SearchAsync(Expression<Func<OrderDetail, bool>> expression, bool setDto = true)
        {
            if (setDto)
                return await _context.OrderDetails.Where(expression).ToListAsync();
            else
            {
                var entityList = await _context.OrderDetails
                    .Include(c => c.Product)
                    .Include(s => s.Order)
                    .Where(expression)
                    .Select(p => new OrderDetail
                    {
                        Id = p.Id,
                        ProductId = p.ProductId,
                        OrderId = p.OrderId,
                        UnitPrice = p.UnitPrice,
                        Quantity = p.Quantity,
                        Discount = p.Discount,
                        Status = p.Status,
                        Product = p.Product != null ? new Product
                        {
                            Id = p.Product.Id,
                            ProductName = p.Product.ProductName,
                            CategoryId = p.Product.CategoryId,
                            Status = p.Product.Status,
                            OrderDetails = null // Ngăn chặn truy vấn ngược
                        } : null,

                        Order = p.Order != null ? new Order
                        {
                            Id = p.Order.Id,
                            CustomerId = p.Order.CustomerId,
                            EmployeeId = p.Order.EmployeeId,
                            Status = p.Order.Status,
                            Employee = null // Ngăn chặn truy vấn ngược
                        } : null,
                    })
                    .ToListAsync();

                return entityList;
            }
        }



        public async Task<OrderDetail> CreateAsync(OrderDetail entity)
        {
            _context.OrderDetails.Add(entity);
            if( await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<OrderDetail> UpdateAsync(OrderDetail entity)
        {
            if (CheckExists(entity.Id.Value))
            {
                _context.Entry(entity).State = EntityState.Modified;
                if ( await _context.SaveChangesAsync() > 0 )
                    return entity;
            }
            return null!;
        }

        public int Delete(int orderId, int productId)
        {
            var entity = _context.OrderDetails.Find(orderId, productId);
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
            return _context.OrderDetails.Any(e => e.Id == id);
        }
        public async Task<int> MaxIdAsync(int id)
        {
            return await _context.OrderDetails.MaxAsync(x => x.Id.Value);
        }
        public async Task<int> MinIdAsync(int id)
        {
            return await _context.OrderDetails.MinAsync(x => x.Id.Value);
        }
    }
}
