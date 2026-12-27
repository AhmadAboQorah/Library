using LibraryApplication.Behaviors;
using LibraryApplication.Common;
using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Interfaces.IRepository;
using MediatR;

namespace LibraryApplication.Features.Authors.Queries.GetAuthors;

public record GetAuthorsQuery(AuthorQueryParameters Parameters)
    : IRequest<PagedResult<AuthorDto>>, ICacheableQuery
{
    public string CacheKey => CacheKeys.ForPaged("authors", Parameters);
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(5);
}

public class GetAuthorsQueryHandler : IRequestHandler<GetAuthorsQuery, PagedResult<AuthorDto>>
{
    private readonly IAuthorRepository _authors;
    public GetAuthorsQueryHandler(IAuthorRepository authors) => _authors = authors;

    public Task<PagedResult<AuthorDto>> Handle(GetAuthorsQuery request, CancellationToken cancellationToken) =>
        _authors.GetAllAsync(request.Parameters);
}