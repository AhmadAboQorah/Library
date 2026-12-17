using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Authors.Queries.GetAuthorById;

public record GetAuthorByIdQuery(int Id) : IRequest<AuthorDto>;

public class GetAuthorByIdQueryHandler : IRequestHandler<GetAuthorByIdQuery, AuthorDto>
{
    private readonly IAuthorRepository _authors;
    private readonly IMapper _mapper;

    public GetAuthorByIdQueryHandler(IAuthorRepository authors, IMapper mapper)
    {
        _authors = authors;
        _mapper = mapper;
    }

    public async Task<AuthorDto> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
    {
        var author = await _authors.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Author not found.");
        return _mapper.Map<AuthorDto>(author);
    }
}