using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace NhomPT_codeAPI.Repositories.OrderManagement
{
    public interface IProductService
    {
        Task<List<Product>> GetListAsync();
        Task<IEnumerable<Product>> SearchAsync(Expression<Func<Product, bool>> expression, bool setDto = true);
        Task<Product> GetAsync(int id, bool useDTO = true);
        Task<Product> CreateAsync(Product entity);
        Task<Product> UpdateAsync(Product entity);
        int Delete(int id);
        Task<int> MaxIdAsync(int id);
        Task<int> MinIdAsync(int id);
        bool CheckExists(int id);
    }


    public class ProductService : IProductService
    {
        private readonly DbWebApibt2part3Context _context;
        public ProductService(DbWebApibt2part3Context context)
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
                      .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }

        public async Task<List<Product>> GetListAsync()
        {
            return await _context.Products.ToListAsync();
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
                        .Where(expression)
                        .Select(p => new Product
                        {
                            Id = p.Id,
                            Productname = p.Productname,
                            Categoryid = p.Categoryid,
                            Supplierid = p.Supplierid,
                            Quantityperunit = p.Quantityperunit,
                            Unitprice = p.Unitprice,
                            Unitsinstock = p.Unitsinstock,
                            Unitsonorder = p.Unitsonorder,
                            Reorderlevel = p.Reorderlevel,
                            Image = p.Image,
                            Discontinued = p.Discontinued,
                            IsDeleted = p.IsDeleted,
                            Status = p.Status,
                            Weight = p.Weight,
                            Category = p.Category != null ? new Category
                            {
                                Id = p.Category.Id,
                                Categoryname = p.Category.Categoryname,
                                Status = p.Category.Status,
                                Products = null // Ngăn chặn truy vấn ngược
                            } : null,
                            Supplier = p.Supplier != null ? new Supplier
                            {
                                Id = p.Supplier.Id,
                                Companyname = p.Supplier.Companyname,
                                Phone = p.Supplier.Phone,
                                Email = p.Supplier.Email,
                                Homepage = p.Supplier.Homepage,
                                AddressId = p.Supplier.AddressId,
                                Status = p.Supplier.Status,
                                Products = null // Đảm bảo không truy vấn ngược
                            } : null

                        })
                        .ToListAsync();

                return entityList;
            }
        }

        public async Task<Product> CreateAsync(Product entity)
        {
            _context.Products.Add(entity);
            if (await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Product> UpdateAsync(Product entity)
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
            try
            {
                var entity = _context.Products.Find(id);
                if (entity != null)
                {
                    _context.Products.Remove(entity); // Sử dụng Remove trực tiếp từ DbSet
                    return _context.SaveChanges(); // Trả về số lượng bản ghi đã được thay đổi
                }
            }
            catch (DbUpdateException ex)
            {
                // Ghi log thông tin lỗi
                Console.WriteLine(ex.InnerException?.Message);
                // Có thể xử lý thêm tùy theo yêu cầu
            }
            return 0; // Trả về 0 nếu không tìm thấy hoặc có lỗi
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
