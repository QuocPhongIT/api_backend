using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.Models;
using Azure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;

namespace _1721031008_BT1_4.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetAsync(int id);
        Task<IEnumerable<T>> GetListAsync();
        Task<IEnumerable<T>> SearchAsync(Expression<Func<T, bool>> expression);
        Task<T> CreateAsync(T entity);
        int Delete(T entity);
        Task<T> UpdateAsync(T entity);
        Task<int> MaxIdAsync(Expression<Func<T, int>> expression);
        Task<int> MinIdAsync(Expression<Func<T, int>> expression);
        Task<T> GetAsync(Expression<Func<T, bool>> predicate);
        Task<T> GetByEmailAsync(string email);
        Task AddAsync(T entity);
        Task<bool> DeleteAsync(T entity);
    }

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApiteachingContext _context;
        protected readonly DbSet<T> _dbSet;
        public GenericRepository(ApiteachingContext dbContext)
        {
            _context = dbContext;
            _dbSet = _context.Set<T>();
        }
        public async Task<T> GetAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        public async Task<IEnumerable<T>> GetListAsync()
        {
            return await _dbSet.ToListAsync();
        }
        public async Task<IEnumerable<T>> SearchAsync(Expression<Func<T, bool>> expression)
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
        public async Task<bool> DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
            return await _context.SaveChangesAsync() > 0; 
        }

    }

}
