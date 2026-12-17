using LibraryApplication.Common;
using LibraryApplication.DTOs.CategoryDtos;
using LibraryApplication.Interfaces.IRepository;
using MediatR;

namespace LibraryApplication.Features.Categories.Queries.GetCategories;

public record GetCategoriesQuery(CategoryQueryParameters Parameters) : IRequest<PagedResult<CategoryDto>>;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, PagedResult<CategoryDto>>
{
    private readonly ICategoryRepository _categories;
    public GetCategoriesQueryHandler(ICategoryRepository categories) => _categories = categories;

    public Task<PagedResult<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken) =>
        _categories.GetAllAsync(request.Parameters);
}