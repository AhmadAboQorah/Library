using LibraryDomain.Entities;
using LibraryDomain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace LibraryApplication.Authorization;

public class LoanOwnerOrAdminRequirement : IAuthorizationRequirement { }

public class LoanOwnerOrAdminHandler : AuthorizationHandler<LoanOwnerOrAdminRequirement, Loan>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, LoanOwnerOrAdminRequirement requirement, Loan loan)
    {
        if (context.User.IsInRole(UserRole.Admin.ToString()))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var sub = context.User.FindFirst("sub")?.Value;
        if (int.TryParse(sub, out var userId) && loan.UserId == userId)
            context.Succeed(requirement);

        return Task.CompletedTask;   
    }
}