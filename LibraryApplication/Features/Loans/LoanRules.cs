using System;
using System.Collections.Generic;
using System.Text;
using LibraryApplication.Interfaces.IRepository;
namespace LibraryApplication.Features.Loans
{
    public class LoanRules
    {
        readonly ILoanRepository _loans;
        readonly IBookRepository _books;
        readonly IUnitOfWork _uow;
        public LoanRules(ILoanRepository loans, IBookRepository books, IUnitOfWork uow)
        {
            _loans = loans;
            _books = books;
            _uow = uow;
        }
        public async Task ValidateLoanAsync(int bookId, int userId)
        {
            var book = await _books.GetByIdAsync(bookId);
            if (book == null)
                throw new Exception("Book not found.");
            if (book.AvailableCopies <= 0)
                throw new Exception("No available copies for this book.");
            var existingLoan = await _loans.HasActiveLoanForBookAsync(userId, bookId);
            if (existingLoan != null)
                throw new Exception("User already has an active loan for this book.");
        }






    }
}
