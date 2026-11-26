using FluentValidation;
using LibraryApplication.DTOs.AuthorDtos;

namespace LibraryApplication.Validators;

public class SaveAuthorDtoValidator : AbstractValidator<SaveAuthorDto>
{
    public SaveAuthorDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Author name is required.")
            .Length(2, 150).WithMessage("Author name must be between 2 and 150 characters.");
        RuleFor(x => x.Bio).MaximumLength(1000).WithMessage("Bio cannot exceed 1000 characters.");
        RuleFor(x => x.Nationality).MaximumLength(100).WithMessage("Nationality cannot exceed 100 characters.");
        RuleFor(x => x.BirthDate)
            .Must(d => d is null || d.Value.Date <= DateTime.UtcNow.Date)
            .WithMessage("Birth date cannot be in the future.");
    }
}