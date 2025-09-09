using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Helpers;
using NhomPT_codeAPI.Models;
using NhomPT_codeAPI.Repositories.LocationData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NhomPT_codeAPI.Controllers.LocationData
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        // Lấy tất cả địa chỉ
        [HttpGet]
        public async Task<ActionResult<Responses<List<AddressDTO>>>> GetAddresses()
        {
            var response = await _addressService.GetAllAddressesAsync();
            return Ok(response);
        }

        // Lấy địa chỉ theo ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Responses<AddressDTO>>> GetAddress(int id)
        {
            var response = await _addressService.GetAddressByIdAsync(id);
            if (!response.IsSuccess)
            {
                return NotFound(response);
            }

            return Ok(response);
        }

        // Tạo địa chỉ mới
        [HttpPost]
        public async Task<ActionResult<Responses<AddressDTO>>> CreateAddress([FromBody] AddressDTO addressDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _addressService.CreateAddressAsync(addressDto);
            if (!response.IsSuccess)
            {
                return BadRequest(response);
            }

            return CreatedAtAction(nameof(GetAddress), new { id = response.Data?.Id }, response);
        }

        // Cập nhật địa chỉ
        [HttpPut("{id}")]
        public async Task<ActionResult<Responses<AddressDTO>>> UpdateAddress(int id, [FromBody] AddressDTO addressDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _addressService.UpdateAddressAsync(id, addressDto);
            if (!response.IsSuccess)
            {
                return NotFound(response);
            }

            return Ok(response);
        }

        // Xóa địa chỉ
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var response = await _addressService.DeleteAddressAsync(id);
            if (!response.IsSuccess)
            {
                return NotFound(response);
            }

            return NoContent();
        }

        // Lấy danh sách quốc gia
        [HttpGet("countries")]
        public async Task<ActionResult<Responses<List<CountryDTO>>>> GetCountries()
        {
            var response = await _addressService.GetCountriesAsync();
            return Ok(response);
        }

        [HttpGet("provinces")]
        public async Task<ActionResult<Responses<List<ProvinceDTO>>>> GetProvincesByCountryName(string countryName)
        {
            if (string.IsNullOrEmpty(countryName))
            {
                return BadRequest("Tên quốc gia không được để trống.");
            }

            // Lấy các tỉnh theo tên quốc gia
            var response = await _addressService.GetProvincesByCountryNameAsync(countryName);

            // Kiểm tra nếu không có tỉnh
            if (response == null || response.Data == null || response.Data.Count == 0)
            {
                return NotFound($"Không tìm thấy tỉnh cho quốc gia: {countryName}");
            }

            return Ok(new Responses<List<ProvinceDTO>>
            {
                Data = response.Data,
                IsSuccess = true,
                Message = "Danh sách tỉnh được lấy thành công"
            });
        }



        // Lấy danh sách huyện theo ID tỉnh
        [HttpGet]
        public async Task<ActionResult<Responses<List<DistrictDTO>>>> GetDistricts(int provinceId)
        {
            var response = await _addressService.GetDistrictsByProvinceIdAsync(provinceId);
            return Ok(response);
        }

        // Lấy danh sách phường theo ID huyện
        [HttpGet]
        public async Task<ActionResult<Responses<List<WardDTO>>>> GetWardsByDistrictId(int districtId)
        {
            var response = await _addressService.GetWardsByDistrictIdAsync(districtId);
            return Ok(response);
        }

    }
}
