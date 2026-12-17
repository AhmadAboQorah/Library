using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Sorting;
using LibraryDomain.Entities;
using LibraryInfrastructure.Extensions;
using LibraryInfrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace LibraryInfrastructure.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly LibraryDbcontext _db;

        public LoanRepository(LibraryDbcontext db)
        {
            _db = db;
        }
        public Task<List<Loan>> GetAllByUserAsync(int userId) =>
         _db.Loans.AsNoTracking()
        .Include(l => l.Book)
        .Where(l => l.UserId == userId)
        .ToListAsync();

        public async Task AddAsync(Loan loan) => await _db.Loans.AddAsync(loan);

        public async Task<int> CountActiveByUserAsync(int userId) =>
            await _db.Loans.CountAsync(l => l.UserId == userId && l.ReturnDate == null);

        public Task<Loan?> GetByIdAsync(int id) =>
            _db.Loans.Include(l => l.Book).Include(l => l.User).FirstOrDefaultAsync(l => l.Id == id);

        public Task<PagedResult<LoanDto>> GetByUserAsync(int userId, LoanQueryParameters p) =>
            FilterSortPageAsync(_db.Loans.AsNoTracking().Where(l => l.UserId == userId), p);

        public Task<PagedResult<LoanDto>> GetOverdueAsync(DateTime nowUtc, LoanQueryParameters p) =>
            FilterSortPageAsync(
                _db.Loans.AsNoTracking().Where(l => l.DueDate < nowUtc && l.ReturnDate == null), p);

        public Task<bool> HasActiveLoanForBookAsync(int userId, int bookId) =>
            _db.Loans.AnyAsync(l => l.UserId == userId && l.BookId == bookId && l.ReturnDate == null);

        private static async Task<PagedResult<LoanDto>> FilterSortPageAsync(
            IQueryable<Loan> query, LoanQueryParameters p)
        {
            if (!string.IsNullOrWhiteSpace(p.Search))
            {
                var s = p.Search.Trim();
                query = query.Where(l => l.Book!.Title.Contains(s) || l.User!.FullName.Contains(s));
            }

            var now = DateTime.UtcNow;
            query = p.Status?.ToLowerInvariant() switch
            {
                "active" => query.Where(l => l.ReturnDate == null && l.DueDate >= now),
                "overdue" => query.Where(l => l.ReturnDate == null && l.DueDate < now),
                "returned" => query.Where(l => l.ReturnDate != null),
                _ => query
            };

            
            return await query
                .ApplySort(p.SortBy, p.SortDirection, LoanSort.Fields, l => l.LoanDate, defaultDescending: true)
                .ProjectToType<LoanDto>()
                .ToPagedResultAsync(p.Page, p.PageSize);
        }
    }
}
