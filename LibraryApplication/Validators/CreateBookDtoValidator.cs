using FluentValidation;
using LibraryApplication.DTOs.BookDtos;

namespace LibraryApplication.Validators;

public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.")
            .MaximumLength(250).WithMessage("Title cannot exceed 250 characters.");
        RuleFor(x => x.ISBN).NotEmpty().WithMessage("ISBN is required.")
            .Length(10, 20).WithMessage("ISBN must be between 10 and 20 characters.");
        RuleFor(x => x.PublishYear)
            .Must(y => y >= 1000 && y <= DateTime.UtcNow.Year)
            .WithMessage("Publish year must be between 1000 and the current year.");
        RuleFor(x => x.TotalCopies).InclusiveBetween(1, 10000)
            .WithMessage("Total copies must be between 1 and 10000.");
        RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("Category is required.");
        RuleFor(x => x.AuthorIds).NotEmpty().WithMessage("A book needs at least one author.");
        RuleForEach(x => x.AuthorIds).GreaterThan(0).WithMessage("Author id is invalid.");
        RuleFor(x => x.Priority).IsInEnum().WithMessage("Priority must be Low, Medium or High.");
    }
}