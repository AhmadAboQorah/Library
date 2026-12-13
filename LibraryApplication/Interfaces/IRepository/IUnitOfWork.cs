using LibraryApplication.Interfaces.IRepository;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IBookRepository Books { get; }
    IAuthorRepository Authors { get; }
    ICategoryRepository Categories { get; }
    ILoanRepository Loans { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}