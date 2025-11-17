# Trading.API - Demo

This is a minimal ASP.NET Core Web API exposing simple endpoints to create and execute a TradeOrder.
It uses the Application and Infrastructure projects to illustrate DDD layering.

Endpoints:
- POST /api/orders  -> create order (body: { amount, currency, quantity })
- POST /api/orders/{id}/execute -> execute order
- GET /api/orders/{id} -> get order

This demo uses EF Core InMemory provider for persistence.
