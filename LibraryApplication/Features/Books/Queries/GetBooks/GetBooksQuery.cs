using LibraryApplication.Common;
using LibraryApplication.DTOs.BookDtos;
using MediatR;

namespace LibraryApplication.Features.Books.Queries.GetBooks;

public record GetBooksQuery(BookQueryParameters Parameters) : IRequest<PagedResult<BookDto>>;