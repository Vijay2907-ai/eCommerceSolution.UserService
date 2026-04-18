using eCommerce.Core.Repository;
using eCommerce.Core.Repository;
using eCommerce.Core.ServiceContracts;
using eCommerce.Infrastructure.Data;
using eCommerce.Infrastructure.Database;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastruction(this IServiceCollection services)
        {
            services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
            services.AddScoped<IUserRepository, UserRespository>();
            services.AddScoped<DatabaseInitializer>();
            services.AddTransient<IUserService, UserService>();
            return services;
        }
    }
}
