# LDRS Backend

## Overview
Backend for LDRS application (Influencer/Consumer Coupon Marketplace).
Built with .NET 10 (Preview), ASP.NET Core Web API, EF Core (PostgreSQL), and SignalR.

## Prerequisites
- .NET 10 SDK (or compatible)
- PostgreSQL Database

## Configuration
Update `src/Ldrs.Api/appsettings.json` with your database connection string and JWT settings.

## Running the API
```bash
dotnet run --project src/Ldrs.Api/Ldrs.Api.csproj
```

## Features
- **Authentication**: Login/Register (JWT)
- **Coupons**: List, Create, Filter by Category/Search/Influencer
- **Promotions**: Influencer Dashboard Stats
- **Chat**: Real-time messaging with SignalR

## Architecture
- **Ldrs.Api**: Web API, Controllers, SignalR Hubs, MediatR Features (Vertical Slices)
- **Ldrs.Core**: Domain Entities
- **Ldrs.Infrastructure**: Database Context (EF Core)
