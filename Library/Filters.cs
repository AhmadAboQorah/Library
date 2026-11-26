using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Library.Filters;

public class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        Console.WriteLine($">>> ValidationFilter ran. Arguments: {context.ActionArguments.Count}");

        foreach (var arg in context.ActionArguments.Values)
        {
            if (arg is null) continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(arg.GetType());
            var service = context.HttpContext.RequestServices.GetService(validatorType);
            Console.WriteLine($">>> {arg.GetType().Name}: validator = {(service is null ? "NOT FOUND" : service.GetType().Name)}");

            if (service is not IValidator validator) continue;

            var result = await validator.ValidateAsync(new ValidationContext<object>(arg));
            Console.WriteLine($">>> {arg.GetType().Name}: IsValid = {result.IsValid}, errors = {result.Errors.Count}");

            if (!result.IsValid)
                throw new ValidationException(result.Errors);
        }

        await next();
    }
}