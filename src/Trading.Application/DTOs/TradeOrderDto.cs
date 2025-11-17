using System;

namespace Trading.Application.DTOs
{
    public record TradeOrderDto(Guid Id, decimal Price, string Currency, int Quantity, bool IsExecuted);
}
