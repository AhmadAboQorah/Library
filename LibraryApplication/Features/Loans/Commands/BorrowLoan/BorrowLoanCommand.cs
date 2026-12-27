using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Fees;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Settings;
using LibraryDomain.Entities;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LibraryApplication.Features.Loans.Commands.BorrowLoan;

public record BorrowLoanCommand(int UserId, int BookId) : IRequest<LoanDto>;

public class BorrowLoanCommandHandler : IRequestHandler<BorrowLoanCommand, LoanDto>
{
    private readonly LateFeeCalculator _calculator;
    private readonly LoanSettings _settings;
    private readonly ILoanRepository _loans;
    private readonly IBookRepository _books;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BorrowLoanCommandHandler> _logger;
    private readonly IMapper _mapper;

    public BorrowLoanCommandHandler(LateFeeCalculator calculator, ILoanRepository loans, IBookRepository books,
                                    IUnitOfWork uow, ILogger<BorrowLoanCommandHandler> logger,
                                    IMapper mapper, IOptions<LoanSettings> options)
    {
        _calculator = calculator;
        _loans = loans;
        _books = books;
        _uow = uow;
        _logger = logger;
        _mapper = mapper;
        _settings = options.Value;
    }

    public async Task<LoanDto> Handle(BorrowLoanCommand request, CancellationToken cancellationToken)
    {
        var userId = request.UserId;
        var bookId = request.BookId;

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
        var dueDate = now.AddDays(_settings.LoanDays);
        var loan = new Loan
        {
            BookId = bookId,
            UserId = userId,
            LoanDate = now,
            DueDate = dueDate,
            Book = book
        };
        book.Borrow(userId, dueDate);  

        await _loans.AddAsync(loan);
        await _uow.SaveChangesAsync();

        _logger.LogInformation(
            "Book borrowed. UserId={UserId} BookId={BookId} LoanId={LoanId} DueDate={DueDate}",
            userId, bookId, loan.Id, loan.DueDate);

        return _mapper.Map<LoanDto>(loan).WithFee(_calculator);
    }
}