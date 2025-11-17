using System;
using System.Threading.Tasks;
using Trading.Application.DTOs;
using Trading.Domain.Entities;
using Trading.Domain.Interfaces;
using Trading.Domain.ValueObjects;

namespace Trading.Application.Services
{
    public class TradeService : ITradeService
    {
        private readonly ITradeOrderRepository _repo;
        public TradeService(ITradeOrderRepository repo)
        {
            _repo = repo;
        }

        public async Task<TradeOrderDto> CreateOrderAsync(decimal amount, string currency, int quantity)
        {
            var id = Guid.NewGuid();
            var order = new TradeOrder(id, new Money(amount, currency), quantity);
            await _repo.AddAsync(order);
            await _repo.SaveChangesAsync();

            return new TradeOrderDto(order.Id, order.Price.Amount, order.Price.Currency, order.Quantity, order.IsExecuted);
        }

        public async Task ExecuteOrderAsync(Guid id)
        {
            var order = await _repo.GetByIdAsync(id);
            if (order == null) throw new InvalidOperationException("Order not found");
            order.Execute();
            await _repo.SaveChangesAsync();
        }

        public async Task<TradeOrderDto?> GetByIdAsync(Guid id)
        {
            var o = await _repo.GetByIdAsync(id);
            if (o == null) return null;
            return new TradeOrderDto(o.Id, o.Price.Amount, o.Price.Currency, o.Quantity, o.IsExecuted);
        }
    }
}
