using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Fees;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Settings;
using LibraryDomain.Entities;
using MapsterMapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LibraryApplication.Services;

public class LoanService : ILoanService
{
    private readonly LateFeeCalculator _calculator;
    private readonly LoanSettings _settings;
    private readonly ILoanRepository _loans;
    private readonly IBookRepository _books;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<LoanService> _logger;
    private readonly IMapper _mapper;

    public LoanService(LateFeeCalculator  calculator,ILoanRepository loans, IBookRepository books, IUnitOfWork uow,
                       ILogger<LoanService> logger, IMapper mapper,
                       IOptions<LoanSettings> options)
    {
        _calculator = calculator;
        _loans = loans;
        _books = books;
        _uow = uow;
        _logger = logger;
        _mapper = mapper;
        _settings = options.Value;
    }

    public async Task<LoanDto> BorrowAsync(int userId, int bookId)
    {
        var book = await _books.GetByIdAsync(bookId, track: true)
            ?? throw new NotFoundException("Book not found.");

        if (book.AvailableCopies <= 0)
            throw new BusinessRuleException("This book is not available right now (no copies left).");

        if (await _loans.CountActiveByUserAsync(userId) >= _settings.MaxActiveLoans)
            throw new BusinessRuleException(
                $"You cannot borrow more than {_settings.MaxActiveLoans} books at the same time.");

        if (await _loans.HasActiveLoanForBookAsync(userId, bookId))
            throw new BusinessRuleException("You already have an active loan for this book.");

        var now = DateTime.UtcNow;
        var loan = new Loan
        {
            BookId = bookId,
            UserId = userId,
            LoanDate = now,
            DueDate = now.AddDays(_settings.LoanDays),
            Book = book
        };
        book.AvailableCopies--;

        await _loans.AddAsync(loan);
        await _uow.SaveChangesAsync();

        // سجل منظّم: الحقول بين {} تُحفظ كبيانات قابلة للبحث (ليس نصاً مدمجاً)
        _logger.LogInformation(
            "Book borrowed. UserId={UserId} BookId={BookId} LoanId={LoanId} DueDate={DueDate}",
            userId, bookId, loan.Id, loan.DueDate);

        return WithFee(_mapper.Map<LoanDto>(loan));
    }

    public async Task<LoanDto> ReturnAsync(int userId, int loanId)
    {
        var loan = await _loans.GetByIdAsync(loanId)
            ?? throw new NotFoundException("Loan not found.");

        if (loan.UserId != userId)
            throw new ForbiddenException("You can only return your own loans.");

        if (loan.ReturnDate != null)
            throw new BusinessRuleException("This book was already returned.");

        var now = DateTime.UtcNow;
        loan.ReturnDate = now;
        var book = loan.Book
            ?? throw new InvalidOperationException("Loan was loaded without its Book.");
        book.AvailableCopies++;

        await _uow.SaveChangesAsync();

        _logger.LogInformation(
            "Book returned. UserId={UserId} LoanId={LoanId} BookId={BookId}",
            userId, loanId, loan.BookId);

        return WithFee(_mapper.Map<LoanDto>(loan));
    }

    public async Task<PagedResult<LoanDto>> GetMyLoansAsync(int userId, LoanQueryParameters p)
    {
        var result = await _loans.GetByUserAsync(userId, p);
        foreach (var dto in result.Items) WithFee(dto);
        return result;
    }

    public async Task<PagedResult<LoanDto>> GetOverdueAsync(LoanQueryParameters p)
    {
        var result = await _loans.GetOverdueAsync(DateTime.UtcNow, p);
        foreach (var dto in result.Items) WithFee(dto);
        return result;
    }

    private LoanDto WithFee(LoanDto dto)
    {
        dto.LateFee = _calculator.Calculate(dto.LoanDate, dto.DueDate, dto.ReturnDate);
        return dto;
    }
}
