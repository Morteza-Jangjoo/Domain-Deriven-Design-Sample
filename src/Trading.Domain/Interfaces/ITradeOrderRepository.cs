using System;
using System.Threading.Tasks;
using Trading.Domain.Entities;

namespace Trading.Domain.Interfaces
{
    public interface ITradeOrderRepository
    {
        Task<TradeOrder?> GetByIdAsync(Guid id);
        Task AddAsync(TradeOrder order);
        Task SaveChangesAsync();
    }
}
