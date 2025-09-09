using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Repositories
{
    public interface ICategoryService
    {
        Task<List<Category>> GetListAsync();
        Task<IEnumerable<Category>> SearchAsync(Expression<Func<Category, bool>> expression, bool setDto = true);
        Task<Category> GetAsync(int id, bool useDTO = true);
        Task<Category> CreateAsync(Category entity);
        Task<Category> UpdateAsync(Category entity);
        int Delete(int id);
        Task<int> MaxIdAsync(int id);
        Task<int> MinIdAsync(int id);
        bool CheckExists(int id);
    }


    public class CategoryService : ICategoryService
    {
        private readonly ApiteachingContext _context;        
        public CategoryService(ApiteachingContext context)
        {
            _context = context;            
        }
        public async Task<Category> GetAsync(int id, bool useDTO = true)
        {
            if(useDTO)
                return await _context.Categories.FindAsync(id);
            else
            {
                var entity = await _context.Categories
                      .Include(c => c.Products)
                      .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }
       
        public async Task<List<Category>> GetListAsync()
        {
            return await _context.Categories.ToListAsync();            
        }

        public async Task<IEnumerable<Category>> SearchAsync(Expression<Func<Category, bool>> expression, bool setDto = true)
        {
            if (setDto)
            {
                return await _context.Categories.Where(expression).ToListAsync();
            }
            else
            {
                var entityList = await _context.Categories
                    .Include(c => c.Products)
                    .Where(expression)
                    .Select(p => new Category
                    {
                        Id = p.Id,
                        CategoryName = p.CategoryName,
                        ParentId = p.ParentId,
                        Description = p.Description,
                        Picture = p.Picture,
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




        public async Task<Category> CreateAsync(Category entity)
        {
            _context.Categories.Add(entity);
            if( await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Category> UpdateAsync(Category entity)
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
            var entity = _context.Categories.Find(id);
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
            return _context.Categories.Any(e => e.Id == id);
        }
        public async Task<int> MaxIdAsync(int id)
        {
            return await _context.Categories.MaxAsync(x => x.Id);
        }
        public async Task<int> MinIdAsync(int id)
        {
            return await _context.Categories.MinAsync(x => x.Id);
        }
    }
}
