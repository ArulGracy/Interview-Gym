using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProIdentity.Application.Interfaces;
using ProIdentity.Infrastructure.Data;
using ProIdentity.Infrastructure.Repositories;
using ProIdentity.Infrastructure.Services;
using ProIdentity.Infrastructure.UnitOfWork;

namespace ProIdentity.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"))
            );

            services.AddScoped<IUnitOfWork, UnitOfWorks>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddScoped<JwtService>();
            services.AddScoped<FileStorageService>();
            services.AddScoped<EmailService>();
            services.AddScoped<PaymentService>();

            return services;
        }
    }
}
