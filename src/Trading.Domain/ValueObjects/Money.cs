namespace Trading.Domain.ValueObjects
{
    public record Money(decimal Amount, string Currency);
}

namespace Trading.Domain.Entities
{
    using Trading.Domain.ValueObjects;
}
