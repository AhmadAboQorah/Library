using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using MediatR;

namespace LibraryApplication.Features.Books.Commands.DeleteBook;

public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand>
{
    private readonly IBookRepository _books;
    private readonly IUnitOfWork _uow;

    public DeleteBookCommandHandler(IBookRepository books, IUnitOfWork uow)
    {
        _books = books;
        _uow = uow;
    }

    public async Task Handle(DeleteBookCommand request, CancellationToken cancellationToken)
    {
        var book = await _books.GetByIdAsync(request.Id, track: true)
            ?? throw new NotFoundException("Book not found.");

        if (await _books.HasLoansAsync(request.Id))
            throw new BusinessRuleException("This book has loan history and cannot be deleted.");

        _books.Remove(book);
        await _uow.SaveChangesAsync();
    }
}