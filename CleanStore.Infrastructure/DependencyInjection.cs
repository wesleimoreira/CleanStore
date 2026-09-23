using CleanStore.Domain.Abstractions;
using CleanStore.Domain.Repositories;
using CleanStore.Infrastructure.Data;
using CleanStore.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CleanStore.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
