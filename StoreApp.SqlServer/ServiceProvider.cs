using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StoreApp.Application.Data;

namespace StoreApp.SqlServer
{
    public static class ServiceProvider
    {
        public static IServiceCollection AddSqlServer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAppDbContext, StoreDbContext>();
            services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration["ConnectionStrings:StoreDbConnection"]);
            });

            return services;
        }
    }
}
