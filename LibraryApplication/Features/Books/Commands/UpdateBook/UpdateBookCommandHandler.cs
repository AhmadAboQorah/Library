using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace LibraryApplication.Features.Books.Commands.UpdateBook;

public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand>
{
    private readonly IBookRepository _books;
    private readonly IUnitOfWork _uow;
    private readonly BookRules _rules;
    private readonly ILogger<UpdateBookCommandHandler> _logger;

    public UpdateBookCommandHandler(IBookRepository books, IUnitOfWork uow, BookRules rules,
                                    ILogger<UpdateBookCommandHandler> logger)
    {
        _books = books;
        _uow = uow;
        _rules = rules;
        _logger = logger;
    }

    public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var dto = request.Dto;

        var book = await _books.GetByIdAsync(id, track: true)
            ?? throw new NotFoundException("Book not found.");

        var authorIds = dto.AuthorIds.Distinct().ToList();
        await _rules.ValidateAsync(dto, authorIds, id);

        var onLoan = book.TotalCopies - book.AvailableCopies;
        if (dto.TotalCopies < onLoan)
            throw new BusinessRuleException(
                $"TotalCopies cannot be less than the {onLoan} copies currently on loan.");

        var oldPriority = book.Priority;

        book.Title = dto.Title.Trim();
        book.ISBN = dto.ISBN.Trim();
        book.PublishYear = dto.PublishYear;
        book.TotalCopies = dto.TotalCopies;
        book.AvailableCopies = dto.TotalCopies - onLoan;
        book.CategoryId = dto.CategoryId;
        book.Priority = dto.Priority;

        var toRemove = book.BookAuthors.Where(x => !authorIds.Contains(x.AuthorId)).ToList();
        foreach (var link in toRemove)
            book.BookAuthors.Remove(link);

        foreach (var authorId in authorIds.Where(a => book.BookAuthors.All(x => x.AuthorId != a)))
            book.BookAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = authorId });

        await _uow.SaveChangesAsync();

        if (oldPriority != book.Priority)
        {
            _logger.LogInformation(
                "Book priority changed. BookId={BookId} OldPriority={OldPriority} NewPriority={NewPriority}",
                book.Id, oldPriority, book.Priority);
        }
    }
}