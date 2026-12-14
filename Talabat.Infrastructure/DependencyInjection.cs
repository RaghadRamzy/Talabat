using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Interfaces;
using Talabat.Core.Interfaces;
using Talabat.Infrastructure.Data.Contexts;
using Talabat.Infrastructure.Interceptor;
using Talabat.Infrastructure.Repositories;

namespace Talabat.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<StoreContext>((serviceProvider,options) =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"));
                options.AddInterceptors(
                     serviceProvider.GetRequiredService<AuditInterceptor>());
            });
            services.AddScoped<AuditInterceptor>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>)); // <> means it works with any type of entity { product , category,...}
            services.AddHealthChecks()
               .AddDbContextCheck<StoreContext>(
                name: "Database",
                tags: new[] { "ready" });  // Add health checks service for StoreContext with a custom name and tag
            return services;
        }
    }
}
