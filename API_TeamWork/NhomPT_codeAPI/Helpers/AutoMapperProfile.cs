using NhomPT_codeAPI.Models;
using NhomPT_codeAPI.DTO;
using AutoMapper;

namespace NhomPT_codeAPI.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {

            CreateMap<Product, ProductDTO>().ReverseMap();
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Supplier, SupplierDTO>().ReverseMap();
            CreateMap<Shipper, ShipperDTO>().ReverseMap();
            CreateMap<Customer, CustomerDTO>().ReverseMap();

            CreateMap<Employee, EmployeeDTO>().ReverseMap();
            CreateMap<Order, OrderDTO>().ReverseMap();
            CreateMap<OrderDetail, OrderDetailDTO>().ReverseMap();
            CreateMap<Account, AccountDTO>().ReverseMap();
            CreateMap<Address, AddressDTO>().ReverseMap();
            // Ánh xạ cho Country và CountryDTO
            CreateMap<Country, CountryDTO>().ReverseMap();

            // Ánh xạ cho Province và ProvinceDTO
            CreateMap<Province, ProvinceDTO>().ReverseMap();

            // Ánh xạ cho District và DistrictDTO
            CreateMap<District, DistrictDTO>().ReverseMap();

            // Ánh xạ cho Ward và WardDTO
            CreateMap<Ward, WardDTO>().ReverseMap();
        }
    }
}
