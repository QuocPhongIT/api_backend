using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Repositories
{
    public interface ISupplierService
    {
        Task<List<Supplier>> GetListAsync();
        Task<IEnumerable<Supplier>> SearchAsync(Expression<Func<Supplier, bool>> expression, bool setDto = true);
        Task<Supplier> GetAsync(int id, bool useDTO = true);
        Task<Supplier> CreateAsync(Supplier entity);
        Task<Supplier> UpdateAsync(Supplier entity);
        int Delete(int id);
        Task<int> MaxIdAsync(int id);
        Task<int> MinIdAsync(int id);
        bool CheckExists(int id);
    }


    public class SupplierService : ISupplierService
    {
        private readonly ApiteachingContext _context;        
        public SupplierService(ApiteachingContext context)
        {
            _context = context;            
        }
        public async Task<Supplier> GetAsync(int id, bool useDTO = true)
        {
            if(useDTO)
                return await _context.Suppliers.FindAsync(id);
            else
            {
                var entity = await _context.Suppliers
                      .Include(c => c.Products)
                      .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }
       
        public async Task<List<Supplier>> GetListAsync()
        {
            return await _context.Suppliers.ToListAsync();            
        }

        public async Task<IEnumerable<Supplier>> SearchAsync(Expression<Func<Supplier, bool>> expression, bool setDto = true)
        {
            if (setDto)
            {
                return await _context.Suppliers.Where(expression).ToListAsync();
            }
            else
            {
                var entityList = await _context.Suppliers
                    .Include(c => c.Products)
                    .Where(expression)
                    .Select(p => new Supplier
                    {
                        Id = p.Id,
                        CompanyName = p.CompanyName,
                        ContactName = p.ContactName,
                        ContactTitle = p.ContactTitle,
                        Email = p.Email,
                        Phone = p.Phone,
                        HomePage = p.HomePage,
                        AddressId = p.AddressId,
                        Status = p.Status,
                        Products = p.Products.Select(product => new Product
                        {
                            Id = product.Id,
                            ProductName = product.ProductName,
                            SupplierId = product.SupplierId,
                            QuantityPerUnit = product.QuantityPerUnit,
                            UnitPrice = product.UnitPrice,
                            UnitsInStock = product.UnitsInStock,
                            UnitsOnOrder = product.UnitsOnOrder,
                            ReorderLevel = product.ReorderLevel,
                            Discontinued = product.Discontinued,
                            Weight = product.Weight,
                            Status = product.Status,
                            Supplier = null // Ngăn chặn truy vấn ngược
                        }).ToList() // Chuyển đổi sang danh sách
                    })
                    .ToListAsync();

                return entityList;
            }
        }




        public async Task<Supplier> CreateAsync(Supplier entity)
        {
            _context.Suppliers.Add(entity);
            if( await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Supplier> UpdateAsync(Supplier entity)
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
            var entity = _context.Suppliers.Find(id);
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
            return _context.Suppliers.Any(e => e.Id == id);
        }
        public async Task<int> MaxIdAsync(int id)
        {
            return await _context.Suppliers.MaxAsync(x => x.Id);
        }
        public async Task<int> MinIdAsync(int id)
        {
            return await _context.Suppliers.MinAsync(x => x.Id);
        }
    }
}
