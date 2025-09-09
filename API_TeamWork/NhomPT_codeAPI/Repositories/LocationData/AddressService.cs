using NhomPT_codeAPI.Helpers;
using NhomPT_codeAPI.DTO;
using AutoMapper;
using NhomPT_codeAPI.Models;
using NhomPT_codeAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;


namespace NhomPT_codeAPI.Repositories.LocationData
{
    public interface IAddressService
    {
        Task<Responses<List<AddressDTO>>> GetAllAddressesAsync();
        Task<Responses<AddressDTO?>> GetAddressByIdAsync(int id);
        Task<Responses<AddressDTO>> CreateAddressAsync(AddressDTO addressDto);
        Task<Responses<AddressDTO>> UpdateAddressAsync(int id, AddressDTO addressDto);
        Task<Responses<bool>> DeleteAddressAsync(int id);

        Task<Responses<List<CountryDTO>>> GetCountriesAsync();
        Task<Responses<List<ProvinceDTO>>> GetProvincesByCountryNameAsync(string countryName);
        Task<Responses<List<DistrictDTO>>> GetDistrictsByProvinceIdAsync(int provinceId);
        Task<Responses<List<WardDTO>>> GetWardsByDistrictIdAsync(int districtId);
    }
    public class AddressService : IAddressService
    {
        private readonly DbWebApibt2part3Context _context;
        private readonly IMapper _mapper;

        public AddressService(DbWebApibt2part3Context context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Responses<List<AddressDTO>>> GetAllAddressesAsync()
        {
            var addresses = await _context.Addresses
                .Where(a => !a.IsDeleted)
                .ToListAsync();

            return new Responses<List<AddressDTO>>
            {
                IsSuccess = true,
                Data = _mapper.Map<List<AddressDTO>>(addresses)
            };
        }

        public async Task<Responses<AddressDTO?>> GetAddressByIdAsync(int id)
        {
            var address = await _context.Addresses.FindAsync(id);
            if (address == null || address.IsDeleted)
            {
                return new Responses<AddressDTO?>
                {
                    IsSuccess = false,
                    Message = "Address not found or deleted"
                };
            }

            return new Responses<AddressDTO?>
            {
                IsSuccess = true,
                Data = _mapper.Map<AddressDTO>(address)
            };
        }

        public async Task<Responses<AddressDTO>> CreateAddressAsync(AddressDTO addressDto)
        {
            try
            {
                var maxId = await _context.Addresses.MaxAsync(a => (int?)a.Id) ?? 0;
                addressDto.Id = maxId + 1;
                var address = _mapper.Map<Address>(addressDto);

                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();

                return new Responses<AddressDTO>
                {
                    IsSuccess = true,
                    Data = _mapper.Map<AddressDTO>(address)
                };
            }
            catch (Exception ex)
            {
                return new Responses<AddressDTO>
                {
                    IsSuccess = false,
                    Message = "Could not create address: " + ex.Message
                };
            }
        }

        public async Task<Responses<AddressDTO>> UpdateAddressAsync(int id, AddressDTO addressDto)
        {
            try
            {
                var address = await _context.Addresses.FindAsync(id);
                if (address == null || address.IsDeleted)
                {
                    return new Responses<AddressDTO>
                    {
                        IsSuccess = false,
                        Message = "Address not found or deleted"
                    };
                }

                _mapper.Map(addressDto, address);
                await _context.SaveChangesAsync();

                return new Responses<AddressDTO>
                {
                    IsSuccess = true,
                    Data = _mapper.Map<AddressDTO>(address)
                };
            }
            catch (Exception ex)
            {
                return new Responses<AddressDTO>
                {
                    IsSuccess = false,
                    Message = "Could not update address: " + ex.Message
                };
            }
        }

        public async Task<Responses<bool>> DeleteAddressAsync(int id)
        {
            var address = await _context.Addresses.FindAsync(id);
            if (address == null || address.IsDeleted)
            {
                return new Responses<bool>
                {
                    IsSuccess = false,
                    Message = "Address not found or already deleted"
                };
            }

            address.IsDeleted = true; // Đánh dấu là đã xóa
            await _context.SaveChangesAsync();

            return new Responses<bool>
            {
                IsSuccess = true,
                Data = true
            };
        }
        public async Task<Responses<List<CountryDTO>>> GetCountriesAsync()
        {
            var countries = await _context.Countries.ToListAsync();
            return new Responses<List<CountryDTO>>
            {
                IsSuccess = true,
                Message = "Lấy danh sách quốc gia thành công.",
                Data = _mapper.Map<List<CountryDTO>>(countries)
            };
        }

        public async Task<Responses<List<ProvinceDTO>>> GetProvincesByCountryNameAsync(string countryName)
        {
            // Tìm quốc gia theo tên
            var country = await _context.Countries
                .FirstOrDefaultAsync(c => c.CountryName == countryName);

            // Nếu không tìm thấy quốc gia theo tên
            if (country == null)
            {
                return new Responses<List<ProvinceDTO>>
                {
                    IsSuccess = false,
                    Message = $"Không tìm thấy quốc gia với tên: {countryName}",
                    Data = new List<ProvinceDTO>()
                };
            }

            // Lấy các tỉnh thành dựa trên CountryId
            var provinces = await _context.Provinces
                .Where(p => p.CountryId == country.CountryId)
                .ToListAsync();

            // Trả về kết quả
            return new Responses<List<ProvinceDTO>>
            {
                IsSuccess = true,
                Message = "Lấy danh sách tỉnh thành công.",
                Data = _mapper.Map<List<ProvinceDTO>>(provinces)
            };
        }



        public async Task<Responses<List<DistrictDTO>>> GetDistrictsByProvinceIdAsync(int provinceId)
        {
            var districts = await _context.Districts
                .Where(d => d.ProvinceId == provinceId)
                .ToListAsync();

            return new Responses<List<DistrictDTO>>
            {
                IsSuccess = true,
                Message = "Lấy danh sách huyện thành công.",
                Data = _mapper.Map<List<DistrictDTO>>(districts)
            };
        }

        public async Task<Responses<List<WardDTO>>> GetWardsByDistrictIdAsync(int districtId)
        {
            var wards = await _context.Wards
                .Where(w => w.DistrictId == districtId)
                .ToListAsync();

            return new Responses<List<WardDTO>>
            {
                IsSuccess = true,
                Message = "Lấy danh sách phường thành công.",
                Data = _mapper.Map<List<WardDTO>>(wards)
            };
        }

    }
}
