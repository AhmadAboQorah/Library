using FluentValidation;
using LibraryApplication.Features.Authors.Commands.CreateAuthor;
using LibraryApplication.Features.Authors.Commands.UpdateAuthor;
using LibraryApplication.Features.Authors.Queries.GetAuthors;
using LibraryApplication.Features.Books.Commands.CreateBook;
using LibraryApplication.Features.Books.Commands.UpdateBook;
using LibraryApplication.Features.Books.Queries.GetBooks;
using LibraryApplication.Features.Categories.Commands.CreateCategory;
using LibraryApplication.Features.Categories.Commands.UpdateCategory;
using LibraryApplication.Features.Categories.Queries.GetCategories;
using LibraryApplication.Features.Loans.Commands.BorrowLoan;
using LibraryApplication.Features.Loans.Queries.GetMyLoans;
using LibraryApplication.Features.Loans.Queries.GetOverdueLoans;
using LibraryApplication.Validators;

namespace LibraryApplication.Features;

// Books
public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
{ public CreateBookCommandValidator() => RuleFor(x => x.Dto).NotNull().SetValidator(new CreateBookDtoValidator()); }

public class UpdateBookCommandValidator : AbstractValidator<UpdateBookCommand>
{ public UpdateBookCommandValidator() => RuleFor(x => x.Dto).NotNull().SetValidator(new UpdateBookDtoValidator()); }

public class GetBooksQueryValidator : AbstractValidator<GetBooksQuery>
{ public GetBooksQueryValidator() => RuleFor(x => x.Parameters).NotNull().SetValidator(new BookQueryParametersValidator()); }

// Authors
public class CreateAuthorCommandValidator : AbstractValidator<CreateAuthorCommand>
{ public CreateAuthorCommandValidator() => RuleFor(x => x.Dto).NotNull().SetValidator(new SaveAuthorDtoValidator()); }

public class UpdateAuthorCommandValidator : AbstractValidator<UpdateAuthorCommand>
{ public UpdateAuthorCommandValidator() => RuleFor(x => x.Dto).NotNull().SetValidator(new SaveAuthorDtoValidator()); }

public class GetAuthorsQueryValidator : AbstractValidator<GetAuthorsQuery>
{ public GetAuthorsQueryValidator() => RuleFor(x => x.Parameters).NotNull().SetValidator(new AuthorQueryParametersValidator()); }

// Categories
public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{ public CreateCategoryCommandValidator() => RuleFor(x => x.Dto).NotNull().SetValidator(new SaveCategoryDtoValidator()); }

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{ public UpdateCategoryCommandValidator() => RuleFor(x => x.Dto).NotNull().SetValidator(new SaveCategoryDtoValidator()); }

public class GetCategoriesQueryValidator : AbstractValidator<GetCategoriesQuery>
{ public GetCategoriesQueryValidator() => RuleFor(x => x.Parameters).NotNull().SetValidator(new CategoryQueryParametersValidator()); }

// Loans
public class BorrowLoanCommandValidator : AbstractValidator<BorrowLoanCommand>
{ public BorrowLoanCommandValidator() => RuleFor(x => x.BookId).GreaterThan(0).WithMessage("Book is required."); }

public class GetMyLoansQueryValidator : AbstractValidator<GetMyLoansQuery>
{ public GetMyLoansQueryValidator() => RuleFor(x => x.Parameters).NotNull().SetValidator(new LoanQueryParametersValidator()); }

public class GetOverdueLoansQueryValidator : AbstractValidator<GetOverdueLoansQuery>
{ public GetOverdueLoansQueryValidator() => RuleFor(x => x.Parameters).NotNull().SetValidator(new LoanQueryParametersValidator()); }