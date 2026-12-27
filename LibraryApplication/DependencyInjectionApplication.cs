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
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjectionApplication).Assembly);

            // الأول بالقائمة = الأبعد عن الـ Handler، والأخير = الأقرب.
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));     // يقيس كل شي بما فيه الـ Cache
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));  // الطلب غير الصالح ما بيوصل للـ Cache
            cfg.AddOpenBehavior(typeof(CachingBehavior<,>));     // الأقرب للـ Handler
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