using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace NhomPT_codeAPI.Repositories.OrderManagement
{
    public interface IShipperService
    {
        Task<List<Shipper>> GetListAsync();
        Task<IEnumerable<Shipper>> SearchAsync(Expression<Func<Shipper, bool>> expression, bool setDto = true);
        Task<Shipper> GetAsync(int id, bool useDTO = true);
        Task<Shipper> CreateAsync(Shipper entity);
        Task<Shipper> UpdateAsync(Shipper entity);
        int Delete(int id);
        Task<int> MaxIdAsync(int id);
        Task<int> MinIdAsync(int id);
        bool CheckExists(int id);
    }


    public class ShipperService : IShipperService
    {
        private readonly DbWebApibt2part3Context _context;
        public ShipperService(DbWebApibt2part3Context context)
        {
            _context = context;
        }
        public async Task<Shipper> GetAsync(int id, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Shippers.FindAsync(id);
            else
            {
                var entity = await _context.Shippers
                      .Include(s => s.Address)
                      .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }

        public async Task<List<Shipper>> GetListAsync()
        {
            return await _context.Shippers.ToListAsync();
        }

        public async Task<IEnumerable<Shipper>> SearchAsync(Expression<Func<Shipper, bool>> expression, bool setDto = true)
        {
            if (setDto)
                return await _context.Shippers.Where(expression).ToListAsync();
            else
            {
                var entityList = await _context.Shippers
                        .Include(c => c.Address)
                        .Where(expression)
                        .Select(p => new Shipper
                        {
                            Id = p.Id,
                            Companyname = p.Companyname,
                            Phone = p.Phone,
                            IsDeleted = p.IsDeleted,
                            Status = p.Status,
                            AddressId = p.AddressId,
                            Address = p.Address != null ? new Address
                            {
                                Id = p.Address.Id,
                                AddressText = p.Address.AddressText,
                                Status = p.Address.Status,
                                Shippers = null // Ngăn chặn truy vấn ngược
                            } : null,

                        })
                        .ToListAsync();

                return entityList;
            }
        }

        public async Task<Shipper> CreateAsync(Shipper entity)
        {
            _context.Shippers.Add(entity);
            if (await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }

        public async Task<Shipper> UpdateAsync(Shipper entity)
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
            var entity = _context.Shippers.Find(id);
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
            return _context.Shippers.Any(e => e.Id == id);
        }
        public async Task<int> MaxIdAsync(int id)
        {
            return await _context.Shippers.MaxAsync(x => x.Id);
        }
        public async Task<int> MinIdAsync(int id)
        {
            return await _context.Shippers.MinAsync(x => x.Id);
        }
    }
}
