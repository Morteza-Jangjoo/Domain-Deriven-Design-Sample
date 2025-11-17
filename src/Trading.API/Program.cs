using Microsoft.EntityFrameworkCore;
using Trading.Application.Services;
using Trading.Domain.Interfaces;
using Trading.Infrastructure.Data;
using Trading.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// In-memory EF for demo
builder.Services.AddDbContext<TradingDbContext>(opt => opt.UseInMemoryDatabase("TradingDemo"));
builder.Services.AddScoped<ITradeOrderRepository, TradeOrderRepository>();
builder.Services.AddScoped<ITradeService, TradeService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
