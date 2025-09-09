using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace NhomPT_codeAPI.Repositories.OrderManagement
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
        private readonly DbWebApibt2part3Context _context;
        public OrderDetailService(DbWebApibt2part3Context context)
        {
            _context = context;
        }
        public async Task<OrderDetail> GetAsync(int orderId, int productId, bool useDTO = true)
        {
            if (useDTO)
                return await _context.OrderDetails.FindAsync(orderId, productId);
            else
            {
                var entity = await _context.OrderDetails
                      .Include(c => c.Order)
                      .Include(s => s.Product)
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
                        .Include(c => c.Order)
                        .Include(s => s.Product)
                        .Where(expression)
                        .Select(p => new OrderDetail
                        {
                            ProductId = p.ProductId,
                            OrderId = p.OrderId,
                            Unitprice = p.Unitprice,
                            Quantity = p.Quantity,
                            Discount = p.Discount,
                            IsDeleted = p.IsDeleted,
                            Order = p.Order != null ? new Order
                            {
                                Id = p.Order.Id,
                                CustomerId = p.Order.CustomerId,
                                Status = p.Order.Status,
                                OrderDetails = null // Đảm bảo không truy vấn ngược
                            } : null,
                            Product = p.Product != null ? new Product
                            {
                                Id = p.Product.Id,
                                Productname = p.Product.Productname,
                                Status = p.Product.Status,
                                OrderDetails = null // Ngăn chặn truy vấn ngược
                            } : null,
                        })
                        .ToListAsync();

                return entityList;
            }
        }

        public async Task<OrderDetail> CreateAsync(OrderDetail entity)
        {
            _context.OrderDetails.Add(entity);
            if (await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<OrderDetail> UpdateAsync(OrderDetail entity)
        {
            if (CheckExists(entity.ProductId))
            {
                _context.Entry(entity).State = EntityState.Modified;
                if (await _context.SaveChangesAsync() > 0)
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
            return _context.OrderDetails.Any(e => e.ProductId == id);
        }
        public async Task<int> MaxIdAsync(int id)
        {
            return await _context.OrderDetails.MaxAsync(x => x.ProductId);
        }
        public async Task<int> MinIdAsync(int id)
        {
            return await _context.OrderDetails.MinAsync(x => x.ProductId);
        }
    }
}
