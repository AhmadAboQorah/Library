using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryApplication.Fees;
using LibraryApplication.Interfaces.IRepository;
using MediatR;

namespace LibraryApplication.Features.Loans.Queries.GetMyLoans;

public record GetMyLoansQuery(int UserId, LoanQueryParameters Parameters) : IRequest<PagedResult<LoanDto>>;

public class GetMyLoansQueryHandler : IRequestHandler<GetMyLoansQuery, PagedResult<LoanDto>>
{
    private readonly ILoanRepository _loans;
    private readonly LateFeeCalculator _calculator;

    public GetMyLoansQueryHandler(ILoanRepository loans, LateFeeCalculator calculator)
    {
        _loans = loans;
        _calculator = calculator;
    }

    public async Task<PagedResult<LoanDto>> Handle(GetMyLoansQuery request, CancellationToken cancellationToken)
    {
        var result = await _loans.GetByUserAsync(request.UserId, request.Parameters);
        foreach (var dto in result.Items) dto.WithFee(_calculator);
        return result;
    }
}