using System;
using System.Collections.Generic;

namespace Trading.Domain.Entities
{
    public class TradeOrder : AggregateRoot
    {
        public Guid Id { get; private set; }
        public Money Price { get; private set; }
        public int Quantity { get; private set; }
        public bool IsExecuted { get; private set; }

        public TradeOrder(Guid id, Money price, int quantity)
        {
            Id = id;
            Price = price;
            Quantity = quantity;
            IsExecuted = false;
        }

        public void Execute()
        {
            if (IsExecuted) throw new InvalidOperationException("Order already executed.");
            IsExecuted = true;
            AddDomainEvent(new Events.TradeOrderExecuted(Id, DateTime.UtcNow));
        }
    }
}
