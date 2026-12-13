using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryDomain.Entities;

namespace LibraryApplication.Interfaces.IRepository
{
    public interface ILoanRepository
    {
        Task AddAsync(Loan loan);
        Task<int> CountActiveByUserAsync(int userId);
        Task<Loan?> GetByIdAsync(int id);

        // مقسّمة: لنقاط القوائم في الـ API
        Task<PagedResult<LoanDto>> GetByUserAsync(int userId, LoanQueryParameters p);
        Task<PagedResult<LoanDto>> GetOverdueAsync(DateTime nowUtc, LoanQueryParameters p);

        // كاملة: استعمال داخلي لحساب إحصاءات البروفايل
        Task<List<Loan>> GetAllByUserAsync(int userId);

        Task<bool> HasActiveLoanForBookAsync(int userId, int bookId);
    }
}