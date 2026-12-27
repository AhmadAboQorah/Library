using LibraryApplication.Common;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Common;
using MediatR;

namespace LibraryInfrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbcontext _db;
    private readonly IPublisher _publisher;

    public UnitOfWork(
        LibraryDbcontext db,
        IPublisher publisher,
        IUserRepository users,
        IBookRepository books,
        IAuthorRepository authors,
        ICategoryRepository categories,
        ILoanRepository loans)
    {
        _db = db;
        _publisher = publisher;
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

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // 1) Save first. If this throws, no event is published.
        var result = await _db.SaveChangesAsync(ct);

        // 2) Collect the events from every tracked entity.
        var entities = _db.ChangeTracker.Entries<BaseEntity>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .ToList();
        var events = entities.SelectMany(e => e.DomainEvents).ToList();

        // 3) Publish them.
        foreach (var domainEvent in events)
        {
            var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
            var notification = Activator.CreateInstance(notificationType, domainEvent)!;
            await _publisher.Publish(notification, ct);
        }

        // 4) Clear them.
        entities.ForEach(e => e.ClearDomainEvents());

        return result;
    }
}