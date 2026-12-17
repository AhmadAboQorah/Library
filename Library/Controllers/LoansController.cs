using Library.Extensions;
using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryApplication.Features.Loans.Commands.BorrowLoan;
using LibraryApplication.Features.Loans.Commands.ReturnLoan;
using LibraryApplication.Features.Loans.Queries.GetMyLoans;
using LibraryApplication.Features.Loans.Queries.GetOverdueLoans;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers;

[ApiController]
[Route("api/loans")]
public class LoansController : ControllerBase
{
    private readonly ISender _sender;
    public LoansController(ISender sender) => _sender = sender;

    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<ActionResult<LoanDto>> Borrow(CreateLoanDto dto)
    {
        var loan = await _sender.Send(new BorrowLoanCommand(User.GetUserId(), dto.BookId));
        return StatusCode(StatusCodes.Status201Created, loan);
    }

    [HttpPut("{id:int}/return")]
    [Authorize(Roles = "User")]
    public async Task<ActionResult<LoanDto>> Return(int id) =>
        Ok(await _sender.Send(new ReturnLoanCommand(User.GetUserId(), id)));

    [HttpGet("my")]
    [Authorize(Roles = "User")]
    public async Task<ActionResult<PagedResult<LoanDto>>> My([FromQuery] LoanQueryParameters query) =>
        Ok(await _sender.Send(new GetMyLoansQuery(User.GetUserId(), query)));

    [HttpGet("overdue")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PagedResult<LoanDto>>> Overdue([FromQuery] LoanQueryParameters query) =>
        Ok(await _sender.Send(new GetOverdueLoansQuery(query)));
}