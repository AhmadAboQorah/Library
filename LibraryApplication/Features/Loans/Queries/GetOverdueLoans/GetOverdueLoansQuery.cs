using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryApplication.Fees;
using LibraryApplication.Interfaces.IRepository;
using MediatR;

namespace LibraryApplication.Features.Loans.Queries.GetOverdueLoans;

public record GetOverdueLoansQuery(LoanQueryParameters Parameters) : IRequest<PagedResult<LoanDto>>;

public class GetOverdueLoansQueryHandler : IRequestHandler<GetOverdueLoansQuery, PagedResult<LoanDto>>
{
    private readonly ILoanRepository _loans;
    private readonly LateFeeCalculator _calculator;

    public GetOverdueLoansQueryHandler(ILoanRepository loans, LateFeeCalculator calculator)
    {
        _loans = loans;
        _calculator = calculator;
    }

    public async Task<PagedResult<LoanDto>> Handle(GetOverdueLoansQuery request, CancellationToken cancellationToken)
    {
        var result = await _loans.GetOverdueAsync(DateTime.UtcNow, request.Parameters);
        foreach (var dto in result.Items) dto.WithFee(_calculator);
        return result;
    }
}