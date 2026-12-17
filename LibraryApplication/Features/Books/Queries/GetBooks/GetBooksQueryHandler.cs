using LibraryApplication.Common;
using LibraryApplication.DTOs.BookDtos;
using LibraryApplication.Interfaces.IRepository;
using MediatR;

namespace LibraryApplication.Features.Books.Queries.GetBooks;

public class GetBooksQueryHandler : IRequestHandler<GetBooksQuery, PagedResult<BookDto>>
{
    private readonly IBookRepository _books;

    public GetBooksQueryHandler(IBookRepository books) => _books = books;

    public Task<PagedResult<BookDto>> Handle(GetBooksQuery request, CancellationToken cancellationToken) =>
        _books.SearchAsync(request.Parameters);
}