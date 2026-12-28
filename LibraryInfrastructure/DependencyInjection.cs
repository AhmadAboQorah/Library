using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Interfaces.IServices;
using LibraryInfrastructure.Auth;
using LibraryInfrastructure.Persistence;
using LibraryInfrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryInfrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
            "Missing connection string 'DefaultConnection'. " +
            "Set it with: dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<value>\"");

        services.AddDbContext<LibraryDbcontext>(o =>
            o.UseSqlServer(connectionString));

        // Cache: Redis إذا في نص اتصال، وإلا ذاكرة التطبيق
        var redis = config["Redis:ConnectionString"];
        if (!string.IsNullOrWhiteSpace(redis))
            services.AddStackExchangeRedisCache(o =>
            {
                o.Configuration = redis;
                o.InstanceName = "library:";
            });
        else
            services.AddDistributedMemoryCache();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IAuthorRepository, AuthorRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ILoanRepository, LoanRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddOptions<JwtSettings>()
        .Bind(config.GetSection(JwtSettings.SectionName))
        .Validate(s => !string.IsNullOrWhiteSpace(s.Key) && s.Key.Length >= 32,
              "Jwt:Key is missing or shorter than 32 characters.")
        .Validate(s => !string.IsNullOrWhiteSpace(s.Issuer) && !string.IsNullOrWhiteSpace(s.Audience),
              "Jwt:Issuer and Jwt:Audience are required.")
        .Validate(s => s.ExpiryMinutes > 0, "Jwt:ExpiryMinutes must be positive.")
        .ValidateOnStart();

        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}