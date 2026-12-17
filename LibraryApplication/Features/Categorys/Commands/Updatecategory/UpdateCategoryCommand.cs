using LibraryApplication.DTOs.CategoryDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;
using MapsterMapper;
using MediatR;

namespace LibraryApplication.Features.Categories.Commands.UpdateCategory;

public record UpdateCategoryCommand(int Id, SaveCategoryDto Dto) : IRequest;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand>
{
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateCategoryCommandHandler(ICategoryRepository categories, IUnitOfWork uow, IMapper mapper)
    {
        _categories = categories;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _categories.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Category not found.");

        var name = request.Dto.Name.Trim();
        if (await _categories.NameExistsAsync(name, request.Id))
            throw new BusinessRuleException("A category with this name already exists.");

        _mapper.Map(request.Dto, category);
        await _uow.SaveChangesAsync();
    }
}