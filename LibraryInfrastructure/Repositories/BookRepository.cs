using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.BookDtos;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Sorting;
using LibraryDomain.Entities;
using LibraryInfrastructure.Extensions;
using LibraryInfrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace LibraryInfrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbcontext _db;
    public BookRepository(LibraryDbcontext db) => _db = db;

    private IQueryable<Book> WithDetails() =>
        _db.Books
           .Include(b => b.Category)
           .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author);

    public async Task<PagedResult<BookDto>> SearchAsync(BookQueryParameters p)
    {
        var query = _db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(p.Search))
        {
            var s = p.Search.Trim();
            query = query.Where(b =>
                b.Title.Contains(s) || b.ISBN.Contains(s) ||
                b.PublishYear.ToString().Contains(s) ||
                b.Category!.Name.Contains(s) ||
                b.BookAuthors.Any(ba => ba.Author!.Name.Contains(s)));
        }

        if (p.CategoryId.HasValue)
            {
            query = query.Where(b => b.CategoryId == p.CategoryId.Value);
            }

        if (p.Priority.HasValue)
        { 
            query = query.Where(b => b.Priority == p.Priority.Value);
        }
        return await query
            .ApplySort(p.SortBy, p.SortDirection, BookSort.Fields, b => b.Title)
            .ProjectToType<BookDto>()
            .ToPagedResultAsync(p.Page, p.PageSize);
    }

    public Task<Book?> GetByIdAsync(int id, bool track = false) =>
        (track ? WithDetails() : WithDetails().AsNoTracking())
            .FirstOrDefaultAsync(b => b.Id == id);

    public Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null) =>
        _db.Books.AnyAsync(b => b.ISBN == isbn && (excludeBookId == null || b.Id != excludeBookId));

    public Task<bool> HasLoansAsync(int bookId) =>
        _db.Loans.AnyAsync(l => l.BookId == bookId);

    public async Task AddAsync(Book book) => await _db.Books.AddAsync(book);

    public void Remove(Book book) => _db.Books.Remove(book);
}
