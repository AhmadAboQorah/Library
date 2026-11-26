using FluentValidation;
using LibraryApplication.DTOs.CategoryDtos;

namespace LibraryApplication.Validators;

public class SaveCategoryDtoValidator : AbstractValidator<SaveCategoryDto>
{
    public SaveCategoryDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Category name is required.")
            .Length(2, 100).WithMessage("Category name must be between 2 and 100 characters.");
    }
}