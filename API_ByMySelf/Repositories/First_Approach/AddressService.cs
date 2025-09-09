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
    public class AddressService : IRepository<Address>
    {
        private readonly ApiteachingContext _context;
        public AddressService(ApiteachingContext context)
        {
            _context = context;
        }

        public async Task<Address> GetAsync(int id, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Addresses.FindAsync(id);
            else
            {
                var entity = await _context.Addresses
                                .Include(c => c.Country)
                                .Include(p => p.Province)
                                .Include(q => q.District)
                                .Include(w => w.Ward)
                                .FirstOrDefaultAsync(a => a.Id == id);
                return entity!;
            }
        }

        public async Task<IEnumerable<Address>> GetListAsync()
        {
            return await _context.Addresses.ToListAsync();
        }

        public async Task<IEnumerable<Address>> SearchAsync(Expression<Func<Address, bool>> expression, bool useDTO = true)
        {
            if (useDTO)
                return await _context.Addresses.Where(expression).ToListAsync();
            else
            {
                var list = await _context.Addresses
                        .Include(c => c.Country)
                        .Include(p => p.Province)
                        .Include(d => d.District)
                        .Where(expression)
                        .Select(a => new Address
                        {
                            Id = a.Id,
                            AddressText = a.AddressText,
                            CountryId = a.CountryId,
                            ProvinceId = a.ProvinceId,
                            DistrictId = a.DistrictId,
                            TownId = a.TownId,
                            Latitude = a.Latitude,
                            Longitude = a.Longitude,
                            Notes = a.Notes,
                            CreatedBy = a.CreatedBy,
                            UpdatedBy = a.UpdatedBy,
                            CreatedAt = a.CreatedAt,
                            UpdatedAt = a.UpdatedAt,
                            Status = a.Status,
                            Country = a.Country != null ? new Country
                            {
                                Id = a.Country.Id,
                                Name = a.Country.Name,
                                CountryCode = a.Country.CountryCode,
                                Status = a.Country.Status,
                                Addresses = null // Ngăn chặn truy vấn ngược
                            } : null,
                            Province = a.Province != null ? new Province
                            {
                                Id = a.Province.Id,
                                Name = a.Province.Name,
                                ProvinceCode = a.Province.ProvinceCode,
                                CountryId = a.Province.CountryId,
                                Status = a.Province.Status,
                                Addresses = null // Đảm bảo không truy vấn ngược
                            } : null,
                            District = a.District != null ? new District
                            {
                                Id = a.District.Id,
                                Name = a.District.Name,
                                DistrictCode = a.District.DistrictCode,
                                ProvinceId = a.District.ProvinceId,
                                Status = a.District.Status,
                                Addresses = null //  Ngăn chặn truy vấn ngược
                            } : null,
                            Ward = a.Ward != null ? new Ward
                            {
                                Id = a.Ward.Id,
                                Name = a.Ward.Name,
                                WardCode = a.Ward.WardCode,
                                DistrictId = a.Ward.DistrictId,
                                Status = a.Ward.Status,
                                Addresses = null //  Ngăn chặn truy vấn ngược
                            } : null

                        })
                        .ToListAsync();
                return list;
            }
        }

        public async Task<Address> CreateAsync(Address entity)
        {
            _context.Addresses.Add(entity);
            if (await _context.SaveChangesAsync() > 0)
                return entity;

            return null!;
        }


        public async Task<Address> UpdateAsync(Address entity)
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
            var entity = _context.Addresses.Find(id);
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
            return await _context.Addresses.MaxAsync(x => x.Id);
        }

        public async Task<int> MinIdAsync(int id)
        {
            return await _context.Addresses.MinAsync(x => x.Id);
        }

    }
}
