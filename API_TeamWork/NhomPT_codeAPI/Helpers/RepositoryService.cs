using NhomPT_codeAPI.Models;
using NhomPT_codeAPI.Repositories;
using NhomPT_codeAPI.Repositories.LocationData;
using NhomPT_codeAPI.Repositories.OrderManagement;
using NhomPT_codeAPI.Repositories.UserManagement;
using static NhomPT_codeAPI.Repositories.UserManagement.ICustomerService;


namespace NhomPT_codeAPI.Helpers
{
    public static class RepositoryService
    {

        // Đăng ký các RepositoryService
        public static IServiceCollection MyConfigureRepositoryService(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);
            //Simple Repository
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<IShipperService, ShipperService>();

            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderDetailService, OrderDetailService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            return services;
        }
    }
}
