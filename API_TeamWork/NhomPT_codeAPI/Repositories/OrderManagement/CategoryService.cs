using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace NhomPT_codeAPI.Repositories.OrderManagement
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
        Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId);
    }


    public class CategoryService : ICategoryService
    {
        private readonly DbWebApibt2part3Context _context;
        public CategoryService(DbWebApibt2part3Context context)
        {
            _context = context;
        }
        public async Task<Category> GetAsync(int id, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Categories.FindAsync(id);
            else
            {
                var entity = await _context.Categories
                      .Include(s => s.Products)
                      .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }
        public async Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId)
        {
            return await _context.Products
                .Where(p => p.Categoryid == categoryId && !p.IsDeleted) // Kiểm tra không phải là sản phẩm đã xóa
                .ToListAsync();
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
                        .Include(c => c.Products) // Bao gồm Products để ánh xạ
                        .Where(expression)
                        .Select(p => new Category
                        {
                            Id = p.Id,
                            Categoryname = p.Categoryname,
                            IsDeleted = p.IsDeleted,
                            Description = p.Description,
                            Picture = p.Picture,
                            Status = p.Status,

                            // Kiểm tra Products không null và ánh xạ nó thành một danh sách sản phẩm
                            Products = p.Products != null
                                ? p.Products.Select(product => new Product
                                {
                                    Id = product.Id,
                                    Productname = product.Productname,
                                    Status = product.Status,
                                    Supplier = null // Ngăn chặn truy vấn ngược cho Supplier
                                }).ToList()
                                : new List<Product>(), // Nếu Products null, trả về danh sách rỗng
                        })
                        .ToListAsync();

                return entityList;
            }
        }


        public async Task<Category> CreateAsync(Category entity)
        {
            _context.Categories.Add(entity);
            if (await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Category> UpdateAsync(Category entity)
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
