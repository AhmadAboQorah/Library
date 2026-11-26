using FluentValidation;
using LibraryApplication.DTOs.BookDtos;

namespace LibraryApplication.Validators;

public class UpdateBookDtoValidator : AbstractValidator<UpdateBookDto>
{
    public UpdateBookDtoValidator() => Include(new CreateBookDtoValidator());
}