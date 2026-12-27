using LibraryApplication.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Authorization;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddLibraryAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(o =>
        {
            o.AddPolicy(Policies.CanManageCatalog, p => p.RequireRole("Admin"));
            o.AddPolicy(Policies.CanManageLoans, p => p.RequireRole("Admin"));
            o.AddPolicy(Policies.CanBorrowBooks, p => p.RequireRole("User"));
            o.AddPolicy(Policies.CanReturnLoan, p => p
                .RequireAuthenticatedUser()
                .AddRequirements(new LoanOwnerOrAdminRequirement()));
        });

        services.AddSingleton<IAuthorizationHandler, LoanOwnerOrAdminHandler>();
        return services;
    }
}