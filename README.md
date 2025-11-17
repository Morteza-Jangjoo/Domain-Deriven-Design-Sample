# DDD Sample Project - Trading Demo

This repository contains a simple Domain-Driven Design (DDD) sample in .NET 9.

Projects:
- Trading.Domain : domain entities, value objects, events, repository interfaces
- Trading.Application : application services and DTOs
- Trading.Infrastructure : EF Core (InMemory) context and repository implementations
- Trading.API : ASP.NET Core Web API demo

How to run:
1. Install .NET 9 SDK
2. `cd src/Trading.API`
3. `dotnet run`
4. Use Swagger at http://localhost:5000/swagger (or the port shown) to test endpoints.

Note: This is a minimal demo for educational purposes.
