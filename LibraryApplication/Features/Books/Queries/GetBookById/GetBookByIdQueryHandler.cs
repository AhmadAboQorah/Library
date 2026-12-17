using LibraryApplication.DTOs.BookDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Books.Queries.GetBookById;

public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, BookDto>
{
    private readonly IBookRepository _books;
    private readonly IMapper _mapper;

    public GetBookByIdQueryHandler(IBookRepository books, IMapper mapper)
    {
        _books = books;
        _mapper = mapper;
    }

    public async Task<BookDto> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var book = await _books.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Book not found.");
        return _mapper.Map<BookDto>(book);
    }
}