using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Entities;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Books.Commands.CreateBook;

public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, int>
{
    private readonly IBookRepository _books;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly BookRules _rules;

    public CreateBookCommandHandler(IBookRepository books, IUnitOfWork uow, IMapper mapper, BookRules rules)
    {
        _books = books;
        _uow = uow;
        _mapper = mapper;
        _rules = rules;
    }

    public async Task<int> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var authorIds = dto.AuthorIds.Distinct().ToList();
        await _rules.ValidateAsync(dto, authorIds, null);

        var book = _mapper.Map<Book>(dto);

        foreach (var authorId in authorIds)
            book.BookAuthors.Add(new BookAuthor { AuthorId = authorId });

        await _books.AddAsync(book);
        await _uow.SaveChangesAsync();
        return book.Id;
    }
}