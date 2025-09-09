using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.Models;
using Azure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;

namespace NhomPT_codeAPI.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetAsync(int id);
        Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>> predicate = null);
        Task<IEnumerable<T>> SearchAsync(Expression<Func<T, bool>> expression, bool useDTO = true);
        Task<T> CreateAsync(T entity);
        int Delete(T entity);
        Task<T> UpdateAsync(T entity);
        Task<int> MaxIdAsync(Expression<Func<T, int>> expression);
        Task<int> MinIdAsync(Expression<Func<T, int>> expression);
        Task<T> GetAsync(Expression<Func<T, bool>> predicate);
        Task<T> GetByEmailAsync(string email);
        Task AddAsync(T entity);
        Task<bool> DeleteAsync(T entity);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<bool> UpdateStatusAsync(int id, int status);
        Task<bool> RestoreAsync(int id);
        Task<bool> DeactivateAsync(int id);

    }

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly DbWebApibt2part3Context _context;
        protected readonly DbSet<T> _dbSet;
        public GenericRepository(DbWebApibt2part3Context dbContext)
        {
            _context = dbContext;
            _dbSet = _context.Set<T>();
        }
        public async Task<T> GetAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        public async Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>> predicate = null)
        {
            if (predicate != null)
            {
                return await _context.Set<T>().Where(predicate).ToListAsync();
            }
            return await _context.Set<T>().ToListAsync();
        }
        public async Task<IEnumerable<T>> SearchAsync(Expression<Func<T, bool>> expression, bool useDTO = true)
        {
            return await _dbSet.Where(expression).ToListAsync();
        }
        public async Task<T> CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }
        public int Delete(T entity)
        {
            try
            {                
                _context.Entry(entity).State = EntityState.Deleted;
                var result = _context.SaveChanges();
                return result;
            }
            catch
            {
                return 0;
            }
        }
        public async Task<int> MaxIdAsync(Expression<Func<T, int>> expression)
        {
            return await _dbSet.MaxAsync(expression);
        }
        public async Task<int> MinIdAsync(Expression<Func<T, int>> expression)
        {
            return await _dbSet.MinAsync(expression);

        }
        public async Task<T> GetAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(predicate);
        }

        public async Task<T> GetByEmailAsync(string email)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(a => EF.Property<string>(a, "Email") == email);
        }

        // Phương thức thêm một đối tượng mới
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> UpdateStatusAsync(int id, int status)
        {
            try
            {
                var entity = await _context.Set<T>().FindAsync(id);
                if (entity != null)
                {
                    var property = typeof(T).GetProperty("Status");
                    if (property != null && property.CanWrite)
                    {
                        property.SetValue(entity, status);
                        _context.Set<T>().Update(entity);
                        return await _context.SaveChangesAsync() > 0;
                    }
                }
            }
            catch (Exception)
            {
                // Log exception if needed
                return false;
            }
            return false;
        }

        public async Task<bool> RestoreAsync(int id)
        {
            return await UpdateStatusAsync(id, 0);
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            return await UpdateStatusAsync(id, -1);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
            {
                return await _dbSet.AnyAsync(predicate);
            }
        public async Task<bool> DeleteAsync(T entity)
        {
            if (entity == null)
            {
                return false; // Trả về false nếu đối tượng null
            }

            // Xóa entity từ DbContext
            _context.Set<T>().Remove(entity);

            // Lưu thay đổi vào cơ sở dữ liệu
            var result = await _context.SaveChangesAsync();

            // Nếu có thay đổi (lưu thành công), trả về true
            return result > 0;
        }



    }

}
