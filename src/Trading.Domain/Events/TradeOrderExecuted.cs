using System;

namespace Trading.Domain.Events
{
    public record TradeOrderExecuted(Guid OrderId, DateTime OccurredOn);
}
