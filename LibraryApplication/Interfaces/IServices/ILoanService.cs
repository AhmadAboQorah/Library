using LibraryApplication.Common;
using LibraryApplication.DTOs.CreateLoanDtos;

namespace LibraryApplication.Interfaces;

public interface ILoanService
{
    Task<LoanDto> BorrowAsync(int userId, int bookId);
    Task<LoanDto> ReturnAsync(int userId, int loanId);
    Task<PagedResult<LoanDto>> GetMyLoansAsync(int userId, LoanQueryParameters p);
    Task<PagedResult<LoanDto>> GetOverdueAsync(LoanQueryParameters p);
}