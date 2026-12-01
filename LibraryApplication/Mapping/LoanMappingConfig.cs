using LibraryApplication.DTOs.CreateLoanDtos;
using LibraryDomain.Entities;
using Mapster;

namespace LibraryApplication.Mapping;

public class LoanMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Loan, LoanDto>()
            .Map(d => d.BookTitle, s => s.Book != null ? s.Book.Title : string.Empty)
            .Map(d => d.UserName, s => s.User != null ? s.User.FullName : string.Empty)
            .Map(d => d.IsOverdue, s => s.ReturnDate == null && s.DueDate < DateTime.UtcNow)
            .Map(d => d.Status, s => s.ReturnDate != null ? "Returned"
                                     : s.DueDate < DateTime.UtcNow ? "Overdue" : "Active");
    }
}