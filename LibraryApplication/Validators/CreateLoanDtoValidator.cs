using FluentValidation;
using LibraryApplication.DTOs.CreateLoanDtos;

namespace LibraryApplication.Validators;

public class CreateLoanDtoValidator : AbstractValidator<CreateLoanDto>
{
    public CreateLoanDtoValidator() =>
        RuleFor(x => x.BookId).GreaterThan(0).WithMessage("Book is required.");
}