using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Entities;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Authors.Commands.CreateAuthor;

public record CreateAuthorCommand(SaveAuthorDto Dto) : IRequest<int>;

public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand, int>
{
    private readonly IAuthorRepository _authors;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateAuthorCommandHandler(IAuthorRepository authors, IUnitOfWork uow, IMapper mapper)
    {
        _authors = authors;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<int> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
    {
        var author = _mapper.Map<Author>(request.Dto);
        await _authors.AddAsync(author);
        await _uow.SaveChangesAsync();
        return author.Id;
    }
}