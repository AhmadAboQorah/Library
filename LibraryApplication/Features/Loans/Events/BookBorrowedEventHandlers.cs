using LibraryApplication.Common;
using LibraryDomain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace LibraryApplication.Features.Loans.Events;

public class LogBookBorrowedHandler : INotificationHandler<DomainEventNotification<BookBorrowedEvent>>
{
    private readonly ILogger<LogBookBorrowedHandler> _logger;
    public LogBookBorrowedHandler(ILogger<LogBookBorrowedHandler> logger) => _logger = logger;

    public Task Handle(DomainEventNotification<BookBorrowedEvent> notification, CancellationToken cancellationToken)
    {
        var e = notification.DomainEvent;
        _logger.LogInformation("BookBorrowedEvent: BookId={BookId} UserId={UserId} DueDate={DueDate}",
            e.BookId, e.UserId, e.DueDate);
        return Task.CompletedTask;
    }
}

public class OutOfStockWarningHandler : INotificationHandler<DomainEventNotification<BookBorrowedEvent>>
{
    private readonly ILogger<OutOfStockWarningHandler> _logger;
    public OutOfStockWarningHandler(ILogger<OutOfStockWarningHandler> logger) => _logger = logger;

    public Task Handle(DomainEventNotification<BookBorrowedEvent> notification, CancellationToken cancellationToken)
    {
        var e = notification.DomainEvent;
        if (e.RemainingCopies == 0)
            _logger.LogWarning("Book {BookId} is now out of stock (no available copies left).", e.BookId);
        return Task.CompletedTask;
    }
}