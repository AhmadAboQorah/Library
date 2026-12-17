using LibraryApplication.DTOs.CategoryDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Entities;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(SaveCategoryDto Dto) : IRequest<int>;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, int>
{
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateCategoryCommandHandler(ICategoryRepository categories, IUnitOfWork uow, IMapper mapper)
    {
        _categories = categories;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var name = request.Dto.Name.Trim();
        if (await _categories.NameExistsAsync(name))
            throw new BusinessRuleException("A category with this name already exists.");

        var category = _mapper.Map<Category>(request.Dto);
        await _categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return category.Id;
    }
}