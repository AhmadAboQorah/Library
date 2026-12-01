using FluentValidation;
using LibraryApplication.DTOs.UserDtos;

namespace LibraryApplication.Validators;

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Current password is required.");
        RuleFor(x => x.NewPassword).NotEmpty().WithMessage("New password is required.")
            .Length(6, 100).WithMessage("New password must be between 6 and 100 characters.")
            .NotEqual(x => x.CurrentPassword).WithMessage("New password must be different from the current one.");
    }
}