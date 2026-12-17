using LibraryApplication.DTOs.CategoryDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto>;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto>
{
    private readonly ICategoryRepository _categories;
    private readonly IMapper _mapper;

    public GetCategoryByIdQueryHandler(ICategoryRepository categories, IMapper mapper)
    {
        _categories = categories;
        _mapper = mapper;
    }

    public async Task<CategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _categories.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Category not found.");
        return _mapper.Map<CategoryDto>(category);
    }
}