using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CategoryDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Entities;
using MapsterMapper;

namespace LibraryApplication.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository categories, IUnitOfWork uow, IMapper mapper)
    {
        _categories = categories;
        _uow = uow;
        _mapper = mapper;
    }

    public Task<PagedResult<CategoryDto>> GetAllAsync(CategoryQueryParameters p) =>
        _categories.GetAllAsync(p);

    public async Task<CategoryDto> GetByIdAsync(int id)
    {
        var category = await _categories.GetByIdAsync(id)
            ?? throw new NotFoundException("Category not found.");
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateAsync(SaveCategoryDto dto)
    {
        var name = dto.Name.Trim();     // نبقيه لفحص التكرار
        if (await _categories.NameExistsAsync(name))
            throw new BusinessRuleException("A category with this name already exists.");

        var category = _mapper.Map<Category>(dto);
        await _categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(int id, SaveCategoryDto dto)
    {
        var category = await _categories.GetByIdAsync(id)
            ?? throw new NotFoundException("Category not found.");

        var name = dto.Name.Trim();
        if (await _categories.NameExistsAsync(name, id))
            throw new BusinessRuleException("A category with this name already exists.");

        _mapper.Map(dto, category);
        await _uow.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _categories.GetByIdAsync(id)
            ?? throw new NotFoundException("Category not found.");

        if (await _categories.HasBooksAsync(id))
            throw new BusinessRuleException("This category contains books and cannot be deleted.");

        _categories.Remove(category);
        await _uow.SaveChangesAsync();
    }
}
