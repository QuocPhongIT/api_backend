using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Repositories
{
    //First approach (way 1) about Repository Patten in Powerpoint file
    public class DistrictService : IRepository<District>
    {
        private readonly ApiteachingContext _context;
        public DistrictService(ApiteachingContext context)
        {
            _context = context;
        }

        public async Task<District> GetAsync(int id, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Districts.FindAsync(id);
            else
            {
                var entity = await _context.Districts
                                .Include(c => c.Addresses)
                                .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }

        public async Task<IEnumerable<District>> GetListAsync()
        {
            return await _context.Districts.ToListAsync();
        }
       
    public async Task<IEnumerable<District>> SearchAsync(Expression<Func<District, bool>> expression, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Districts.Where(expression).ToListAsync();
            else
            {
                var list = await _context.Districts
                        .Include(c => c.Addresses)
                        .Where(expression)
                        .Select(a => new District
                        {
                            Id = a.Id,
                            Name = a.Name,
                            DistrictCode = a.DistrictCode,
                            ProvinceId = a.ProvinceId,
                            CreatedBy = a.CreatedBy,
                            UpdatedBy = a.UpdatedBy,
                            CreatedAt = a.CreatedAt,
                            UpdatedAt = a.UpdatedAt,
                            Status = a.Status,
                            Addresses = a.Addresses.Select(a => new Address
                            {
                                Id = a.Id,
                                AddressText = a.AddressText,
                                Status = a.Status,
                            }).ToList()
                        }).ToListAsync();
                return list;
            }
        }
        public async Task<District> CreateAsync(District entity)
        {
            _context.Districts.Add(entity);
            if (await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }


        public async Task<District> UpdateAsync(District entity)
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
            var entity = _context.Districts.Find(id);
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
            return _context.Accounts.Any(e => e.Id == id);
        }

        public async Task<int> MaxIdAsync(int id)
        {
            return await _context.Districts.MaxAsync(x => x.Id);
        }

        public async Task<int> MinIdAsync(int id)
        {
            return await _context.Districts.MinAsync(x => x.Id);
        }

    }
}
