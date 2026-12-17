using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;
using MediatR;

namespace LibraryApplication.Features.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(int Id) : IRequest;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
{
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _uow;

    public DeleteCategoryCommandHandler(ICategoryRepository categories, IUnitOfWork uow)
    {
        _categories = categories;
        _uow = uow;
    }

    public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _categories.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Category not found.");

        if (await _categories.HasBooksAsync(request.Id))
            throw new BusinessRuleException("This category contains books and cannot be deleted.");

        _categories.Remove(category);
        await _uow.SaveChangesAsync();
    }
}