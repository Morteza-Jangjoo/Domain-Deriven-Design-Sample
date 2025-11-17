using System;
using System.Threading.Tasks;
using Trading.Application.DTOs;

namespace Trading.Application.Services
{
    public interface ITradeService
    {
        Task<TradeOrderDto> CreateOrderAsync(decimal amount, string currency, int quantity);
        Task ExecuteOrderAsync(Guid id);
        Task<TradeOrderDto?> GetByIdAsync(Guid id);
    }
}
