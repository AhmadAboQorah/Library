using FluentValidation;
using LibraryApplication.Behaviors;
using LibraryApplication.Fees;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Services;
using LibraryApplication.Settings;
using LibraryApplication.Validators;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace LibraryApplication;

public static class DependencyInjectionApplication
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<LoanSettings>()
            .Bind(configuration.GetSection(LoanSettings.SectionName))
            .Validate(s => s.LoanDays > 0 && s.MaxActiveLoans > 0,
                      "Loan settings must be positive numbers.")
            .ValidateOnStart();
        services.AddMediatR(cfg =>
     cfg.RegisterServicesFromAssembly(typeof(DependencyInjectionApplication).Assembly));
        services.AddScoped<LibraryApplication.Features.Books.BookRules>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjectionApplication).Assembly);

            // Order matters: the first one registered is the OUTERMOST layer.
            // Logging wraps everything, so it also times and records requests that fail validation.
            // Validation comes next, so invalid input is rejected before the Handler ever runs.
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddScoped<LibraryApplication.Features.Books.BookRules>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<LateFeeCalculator>();

        services.AddValidatorsFromAssemblyContaining<LoginDtoValidator>();

        var mapsterConfig = TypeAdapterConfig.GlobalSettings;
        mapsterConfig.Scan(typeof(DependencyInjectionApplication).Assembly);
        services.AddSingleton(mapsterConfig);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}