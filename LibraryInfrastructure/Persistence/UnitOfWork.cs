using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;

namespace LibraryInfrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbcontext _db;

    public UnitOfWork(
        LibraryDbcontext db,
        IUserRepository users,
        IBookRepository books,
        IAuthorRepository authors,
        ICategoryRepository categories,
        ILoanRepository loans)
    {
        _db = db;
        Users = users;
        Books = books;
        Authors = authors;
        Categories = categories;
        Loans = loans;
    }

    public IUserRepository Users { get; }
    public IBookRepository Books { get; }
    public IAuthorRepository Authors { get; }
    public ICategoryRepository Categories { get; }
    public ILoanRepository Loans { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}