using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StoreApp.Application.Services;
using StoreApp.Application.Services.Interfaces;

namespace StoreApp.Application
{
    public static class ServiceProvider
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IStockService, StockService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IWarehouseService, WarehouseService>();
            services.AddScoped<IInvoiceService, InvoiceService>();

            return services;
        }
    }
}