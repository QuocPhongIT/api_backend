using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Repositories
{
    public interface IProductService
    {
        Task<List<Product>> GetListAsync();
        Task<IEnumerable<Product>> SearchAsync(Expression<Func<Product, bool>> expression, bool setDto = true);
        Task<Product> GetAsync(int id, bool useDTO = true);
        Task<Product> CreateAsync(Product entity);
        Task<Product> UpdateAsync(Product entity);
        bool UpdateStatus(int id);
        Task<int> MaxIdAsync(int id);
        Task<int> MinIdAsync(int id);
        bool CheckExists(int id);
    }


    public class ProductService : IProductService
    {
        private readonly ApiteachingContext _context;        
        public ProductService(ApiteachingContext context)
        {
            _context = context;            
        }
        public async Task<Product> GetAsync(int id, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Products.FindAsync(id);
            else
            {
                var entity = await _context.Products

                    .Include(c => c.Category)
                    .Include(s => s.Supplier)
                    .Where(p => p.Status == 1)
                    .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }


        public async Task<List<Product>> GetListAsync()
        {
            return await _context.Products
                .Where(p => p.Status == 1) // Filter for products with Status = 1
                .ToListAsync();
        }


        public async Task<IEnumerable<Product>> SearchAsync(Expression<Func<Product, bool>> expression, bool setDto = true)
        {
            if (setDto)
                return await _context.Products.Where(expression).ToListAsync();
            else
            {
                var entityList = await _context.Products
                    .Include(c => c.Category)
                    .Include(s => s.Supplier)
                    .Where(p => p.Status == 1)
                    .Where(expression)
                    .Select(p => new Product
                    {
                        ProductName = p.ProductName,
                        CategoryId = p.CategoryId,
                        SupplierId = p.SupplierId,
                        QuantityPerUnit = p.QuantityPerUnit,
                        UnitPrice = p.UnitPrice,
                        UnitsInStock = p.UnitsInStock,
                        UnitsOnOrder = p.UnitsOnOrder,
                        ReorderLevel = p.ReorderLevel,
                        Discontinued = p.Discontinued,
                        Weight = p.Weight,
                        Status = p.Status,
                        Category = p.Category != null ? new Category
                        {
                            Id = p.Category.Id,
                            CategoryName = p.Category.CategoryName,
                            Status = p.Category.Status,
                            Picture = null, // Gán null cho Picture bất kể có dữ liệu hay không
                            Products = null // Ngăn chặn truy vấn ngược
                        } : null,

                        Supplier = p.Supplier != null ? new Supplier
                        {
                            Id = p.Supplier.Id,
                            CompanyName = p.Supplier.CompanyName,
                            Phone = p.Supplier.Phone,
                            Email = p.Supplier.Email,
                            HomePage = p.Supplier.HomePage,
                            AddressId = p.Supplier.AddressId,
                            Status = p.Supplier.Status,
                            Products = null // Ngăn chặn truy vấn ngược
                        } : null,
                    })
                    .ToListAsync();

                return entityList;
            }
        }



        public async Task<Product> CreateAsync(Product entity)
        {
            _context.Products.Add(entity);
            if( await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Product> UpdateAsync(Product entity)
        {
            if (CheckExists(entity.Id))
            {
                _context.Entry(entity).State = EntityState.Modified;
                if ( await _context.SaveChangesAsync() > 0 )
                    return entity;
            }
            return null!;
        }

        public bool UpdateStatus(int id)
        {
            try
            {
                var product = _context.Products.Find(id);
                if (product != null)
                {
                    product.Status = -1;
                    _context.Update(product);
                    _context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return false;
        }

        public bool CheckExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
        public async Task<int> MaxIdAsync(int id)
        {
            return await _context.Products.MaxAsync(x => x.Id);
        }
        public async Task<int> MinIdAsync(int id)
        {
            return await _context.Products.MinAsync(x => x.Id);
        }
    }
}
