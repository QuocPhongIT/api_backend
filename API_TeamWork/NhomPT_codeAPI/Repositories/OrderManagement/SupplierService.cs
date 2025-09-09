using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace NhomPT_codeAPI.Repositories.OrderManagement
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
        private readonly DbWebApibt2part3Context _context;
        public SupplierService(DbWebApibt2part3Context context)
        {
            _context = context;
        }
        public async Task<Supplier> GetAsync(int id, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Suppliers.FindAsync(id);
            else
            {
                var entity = await _context.Suppliers
                      .Include(s => s.Address)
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
                        .Include(s => s.Address) // Bao gồm Address
                        .Where(expression)
                        .Select(p => new Supplier
                        {
                            Id = p.Id,
                            Companyname = p.Companyname,
                            Contactname = p.Contactname,
                            Contacttitle = p.Contacttitle,
                            Email = p.Email,
                            Phone = p.Phone,
                            Homepage = p.Homepage,
                            IsDeleted = p.IsDeleted,
                            Status = p.Status,
                            AddressId = p.AddressId,

                            // Kiểm tra Address không null và ánh xạ nó
                            Address = p.Address != null ? new Address
                            {
                                Id = p.Address.Id,
                                AddressText = p.Address.AddressText, // Sửa đúng thuộc tính
                                Status = p.Address.Status,           // Sửa đúng thuộc tính
                                Suppliers = null // Ngăn chặn truy vấn ngược
                            } : null,
                        })
                        .ToListAsync();

                return entityList;
            }
        }


        public async Task<Supplier> CreateAsync(Supplier entity)
        {
            _context.Suppliers.Add(entity);
            if (await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Supplier> UpdateAsync(Supplier entity)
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
