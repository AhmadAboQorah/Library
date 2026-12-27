using LibraryDomain.Common;

namespace LibraryDomain.Events;

public record BookBorrowedEvent(int BookId, int UserId, DateTime DueDate, int RemainingCopies) : IDomainEvent;