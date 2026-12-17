using LibraryApplication.DTOs.BookDtos;
using MediatR;

namespace LibraryApplication.Features.Books.Queries.GetBookById;

public record GetBookByIdQuery(int Id) : IRequest<BookDto>;