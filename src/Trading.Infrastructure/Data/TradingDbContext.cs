using Microsoft.EntityFrameworkCore;
using Trading.Domain.Entities;
using Trading.Domain.ValueObjects;

namespace Trading.Infrastructure.Data
{
    public class TradingDbContext : DbContext
    {
        public TradingDbContext(DbContextOptions<TradingDbContext> options) : base(options) { }

        public DbSet<TradeOrderEntity> Orders { get; set; } = null!;
    }

    // EF-friendly entity to persist TradeOrder
    public class TradeOrderEntity
    {
        public Guid Id { get; set; }
        public decimal PriceAmount { get; set; }
        public string PriceCurrency { get; set; } = "";
        public int Quantity { get; set; }
        public bool IsExecuted { get; set; }
    }
}
