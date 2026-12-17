using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryApplication.Fees;

namespace LibraryApplication.Features.Loans;

public static class LoanDtoExtensions
{
    public static LoanDto WithFee(this LoanDto dto, LateFeeCalculator calculator)
    {
        dto.LateFee = calculator.Calculate(dto.LoanDate, dto.DueDate, dto.ReturnDate);
        return dto;
    }
}