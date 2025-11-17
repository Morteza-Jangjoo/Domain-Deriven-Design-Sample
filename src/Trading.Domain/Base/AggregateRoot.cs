using System.Collections.Generic;

namespace Trading.Domain
{
    public abstract class AggregateRoot
    {
        private readonly List<object> _domainEvents = new();
        public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

        protected void AddDomainEvent(object @event) => _domainEvents.Add(@event);
        protected void ClearDomainEvents() => _domainEvents.Clear();
    }
}
