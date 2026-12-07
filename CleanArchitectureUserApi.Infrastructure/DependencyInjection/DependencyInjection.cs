using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Infrastructure.Persistence.Contexts;
using CleanArchitectureUserApi.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CleanArchitectureUserApi.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using CleanArchitectureUserApi.Application.Abstractions.Identity;
using CleanArchitectureUserApi.Application.Abstractions.Security;
using CleanArchitectureUserApi.Infrastructure.Security;
using Microsoft.Extensions.Options;
using CleanArchitectureUserApi.Application.Abstractions.Files;
using CleanArchitectureUserApi.Infrastructure.Files;

namespace CleanArchitectureUserApi.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddIdentity<ApplicationUser, IdentityRole>() .AddEntityFrameworkStores<ApplicationDbContext>()
                                                                  .AddDefaultTokenProviders();

            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IFileStorageService, FileStorageService>();
            services.AddScoped<IIdentityService, IdentityService>();

            return services;
        }
    }
}
