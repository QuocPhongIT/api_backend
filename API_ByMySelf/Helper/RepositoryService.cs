using _1721031008_BT1_4.Helper;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.Repositories;

namespace _1721031008_BT1_4.Helpers
{
    public static class RepositoryService
    {

        // Đăng ký các RepositoryService
        public static IServiceCollection MyConfigureRepositoryService(this IServiceCollection services)
        {            
            services.AddAutoMapper(typeof(AutoMapperHandler).Assembly);


            //Simple Repository
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<IShipperService, ShipperService>();
            services.AddScoped<IOrderDetailService, OrderDetailService>();
            services.AddScoped<IOrderService, OrderService>();
            //First Approach (way 1) about Repository Patten in Powerpoint file   
            services.AddScoped<IRepository<Address>, AddressService>();
            services.AddScoped<IRepository<Ward>, WardService>();
            services.AddScoped<IRepository<Country>, CountryService>();
            services.AddScoped<IRepository<District>, DistrictService>();
            services.AddScoped<IRepository<Province>, ProvinceService>();

            //Second approach (way 2) about Repository Patten in Powerpoint file
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


            return services;
        }
    }
}
