using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Fees;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace LibraryApplication.Features.Loans.Commands.ReturnLoan;

public record ReturnLoanCommand(int UserId, ClaimsPrincipal Principal, int LoanId) : IRequest<LoanDto>;

public class ReturnLoanCommandHandler : IRequestHandler<ReturnLoanCommand, LoanDto>
{
    private readonly LateFeeCalculator _calculator;
    private readonly ILoanRepository _loans;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ReturnLoanCommandHandler> _logger;
    private readonly IMapper _mapper;

    public ReturnLoanCommandHandler(LateFeeCalculator calculator, ILoanRepository loans, IUnitOfWork uow,
                                    ILogger<ReturnLoanCommandHandler> logger, IMapper mapper)
    {
        _calculator = calculator;
        _loans = loans;
        _uow = uow;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<LoanDto> Handle(ReturnLoanCommand request, CancellationToken cancellationToken)
    {
        var userId = request.UserId;
        var loanId = request.LoanId;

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

        return _mapper.Map<LoanDto>(loan).WithFee(_calculator);
    }
}