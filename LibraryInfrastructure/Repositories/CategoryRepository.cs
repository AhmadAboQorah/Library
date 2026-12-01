using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CategoryDtos;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Sorting;
using LibraryDomain.Entities;
using LibraryInfrastructure.Extensions;
using LibraryInfrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace LibraryInfrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly LibraryDbcontext _db;

        public CategoryRepository(LibraryDbcontext db)
        {
            _db = db;
        }

        public async Task AddAsync(Category category) => await _db.Categories.AddAsync(category);

        public async Task<PagedResult<CategoryDto>> GetAllAsync(CategoryQueryParameters p)
        {
            var query = _db.Categories.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(p.Search))
            {
                var s = p.Search.Trim();
                query = query.Where(c => c.Name.Contains(s));
            }

            return await query
                .ApplySort(p.SortBy, p.SortDirection, CategorySort.Fields, c => c.Name)
                .ProjectToType<CategoryDto>()
                .ToPagedResultAsync(p.Page, p.PageSize);
        }

        public async Task<Category?> GetByIdAsync(int id) => await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);

        public async Task<bool> HasBooksAsync(int categoryId) => await _db.Books.AnyAsync(b => b.CategoryId == categoryId);

        public Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
            _db.Categories.AnyAsync(c => c.Name == name && (excludeId == null || c.Id != excludeId));

        public void Remove(Category category) => _db.Categories.Remove(category);
    }
}
