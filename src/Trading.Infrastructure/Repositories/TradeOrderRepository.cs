using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Trading.Domain.Entities;
using Trading.Domain.Interfaces;
using Trading.Infrastructure.Data;
using Trading.Domain.ValueObjects;

namespace Trading.Infrastructure.Repositories
{
    public class TradeOrderRepository : ITradeOrderRepository
    {
        private readonly TradingDbContext _ctx;

        public TradeOrderRepository(TradingDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task AddAsync(TradeOrder order)
        {
            var e = new TradeOrderEntity
            {
                Id = order.Id,
                PriceAmount = order.Price.Amount,
                PriceCurrency = order.Price.Currency,
                Quantity = order.Quantity,
                IsExecuted = order.IsExecuted
            };
            _ctx.Orders.Add(e);
        }

        public async Task<TradeOrder?> GetByIdAsync(Guid id)
        {
            var e = await _ctx.Orders.FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return null;
            var order = new TradeOrder(e.Id, new Money(e.PriceAmount, e.PriceCurrency), e.Quantity);
            if (e.IsExecuted)
            {
                // mark executed
                // use reflection or method - for demo, recreate and set via Execute if needed
                order.Execute();
            }
            return order;
        }

        public async Task SaveChangesAsync()
        {
            await _ctx.SaveChangesAsync();
        }
    }
}
