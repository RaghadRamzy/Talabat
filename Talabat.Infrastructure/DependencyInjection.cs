using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Interfaces;
using Talabat.Infrastructure.Data.Contexts;
using Talabat.Infrastructure.Repositories;

namespace Talabat.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<StoreContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>)); // <> means it works with any type of entity { product , category,...}

            return services;
        }
    }
}
