using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Authors.Queries.GetAuthorProfile;

public record GetAuthorProfileQuery(int Id) : IRequest<AuthorProfileDto>;

public class GetAuthorProfileQueryHandler : IRequestHandler<GetAuthorProfileQuery, AuthorProfileDto>
{
    private readonly IAuthorRepository _authors;
    private readonly IMapper _mapper;

    public GetAuthorProfileQueryHandler(IAuthorRepository authors, IMapper mapper)
    {
        _authors = authors;
        _mapper = mapper;
    }

    public async Task<AuthorProfileDto> Handle(GetAuthorProfileQuery request, CancellationToken cancellationToken)
    {
        var author = await _authors.GetWithBooksAsync(request.Id)
            ?? throw new NotFoundException("Author not found.");

        return _mapper.Map<AuthorProfileDto>(author);
    }
}