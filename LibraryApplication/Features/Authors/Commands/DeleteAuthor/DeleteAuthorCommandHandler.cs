using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using MediatR;

namespace LibraryApplication.Features.Authors.Commands.DeleteAuthor;

public record DeleteAuthorCommand(int Id) : IRequest;

public class DeleteAuthorCommandHandler : IRequestHandler<DeleteAuthorCommand>
{
    private readonly IAuthorRepository _authors;
    private readonly IUnitOfWork _uow;

    public DeleteAuthorCommandHandler(IAuthorRepository authors, IUnitOfWork uow)
    {
        _authors = authors;
        _uow = uow;
    }

    public async Task Handle(DeleteAuthorCommand request, CancellationToken cancellationToken)
    {
        var author = await _authors.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Author not found.");

        if (await _authors.HasBooksAsync(request.Id))
            throw new BusinessRuleException("This author has books. Remove or change those books first.");

        _authors.Remove(author);
        await _uow.SaveChangesAsync();
    }
}