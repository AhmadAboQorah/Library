using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Authors.Commands.UpdateAuthor;

public record UpdateAuthorCommand(int Id, SaveAuthorDto Dto) : IRequest;

public class UpdateAuthorCommandHandler : IRequestHandler<UpdateAuthorCommand>
{
    private readonly IAuthorRepository _authors;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateAuthorCommandHandler(IAuthorRepository authors, IUnitOfWork uow, IMapper mapper)
    {
        _authors = authors;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task Handle(UpdateAuthorCommand request, CancellationToken cancellationToken)
    {
        var author = await _authors.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Author not found.");

        _mapper.Map(request.Dto, author);
        await _uow.SaveChangesAsync();
    }
}