using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Sorting;
using LibraryDomain.Entities;
using LibraryInfrastructure.Extensions;
using LibraryInfrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace LibraryInfrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly LibraryDbcontext _db;
    public AuthorRepository(LibraryDbcontext db) => _db = db;

    public async Task<PagedResult<AuthorDto>> GetAllAsync(AuthorQueryParameters p)
    {
        var query = _db.Authors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(p.Search))
        {
            var s = p.Search.Trim();
            query = query.Where(a => a.Name.Contains(s) ||
                                     (a.Nationality != null && a.Nationality.Contains(s)));
        }

        return await query
            .ApplySort(p.SortBy, p.SortDirection, AuthorSort.Fields, a => a.Name)
            .ProjectToType<AuthorDto>()
            .ToPagedResultAsync(p.Page, p.PageSize);
    }

    public Task<Author?> GetByIdAsync(int id) =>
        _db.Authors.FirstOrDefaultAsync(a => a.Id == id);

    public Task<List<Author>> GetByIdsAsync(IEnumerable<int> ids) =>
        _db.Authors.Where(a => ids.Contains(a.Id)).ToListAsync();

    public Task<bool> HasBooksAsync(int authorId) =>
        _db.BookAuthors.AnyAsync(x => x.AuthorId == authorId);

    public async Task AddAsync(Author author) => await _db.Authors.AddAsync(author);

    public void Remove(Author author) => _db.Authors.Remove(author);

    public Task<Author?> GetWithBooksAsync(int id) =>
        _db.Authors.AsNoTracking()
            .Include(a => a.BookAuthors!)
                .ThenInclude(ba => ba.Book!)
                    .ThenInclude(b => b.Category)
            .FirstOrDefaultAsync(a => a.Id == id);
}
