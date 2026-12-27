using LibraryDomain.Common;
using MediatR;

namespace LibraryApplication.Common;

public record DomainEventNotification<TEvent>(TEvent DomainEvent) : INotification
    where TEvent : IDomainEvent;