# MOR — Management of Reservations

MOR is a backend application for managing venues and booking halls online. The API enables administrators to maintain a catalogue of halls and additional services, while customers can find an available hall, view its price, and make a reservation.

## Business goals

The system supports the core venue-rental workflow:

1. An administrator creates halls, specifies their capacity and hourly rate, and configures available services with a price for each hall.
2. A customer registers, searches for a hall by capacity, services, and available time slot.
3. A customer chooses a hall and services; the system calculates the final price and saves the booking under the customer account.
4. An administrator reviews booking metrics for a period: booking count, booked hours, revenue, and average booking value, including a hall-by-hall breakdown.

The domain supports time-based pricing rules, such as morning or evening discounts and peak-hour surcharges. A service price belongs to a particular hall rather than to the service itself, allowing the same projector, for example, to have a different price at different venues.

## Features

- Registration and sign-in with email/password and JWT issuance.
- `User` and `Admin` roles; administrative operations are role-protected.
- CRUD operations for halls and additional services.
- Hall search by capacity, services, date, and time range, with pagination.
- Price calculation based on the hourly rate, selected services, and time-based pricing rules.
- Booking summary and hall performance reports.
- Request validation with FluentValidation, centralized error handling, and structured logging through Serilog and Seq.
- Swagger UI in the Development environment.

## Architecture

The solution follows a layered architecture so that business rules do not depend on HTTP or database details:

| Project | Responsibility |
| --- | --- |
| `MOR.Domain` | Domain model: halls, services, bookings, hall-specific service pricing, and rate rules. |
| `MOR.Application` | Application use cases, interfaces, DTOs/commands, and search filters. This layer contains pricing, booking, and reporting logic. |
| `MOR.Infrastructure` | EF Core/PostgreSQL, migrations, ASP.NET Identity, JWT, Mapster, and seed data. |
| `MOR.Web` | ASP.NET Core Web API: controllers, validators, error middleware, and application startup configuration. |
| `MOR.Tests` | NUnit unit tests for hall filtering. |

### Key technical decisions

- **ASP.NET Core / .NET 10** — HTTP API and dependency injection container.
- **EF Core + Npgsql + PostgreSQL** — persistent storage. The hall-to-service relationship is modelled by `HallExtraPrice`, which stores the service price for a particular hall.
- **ASP.NET Core Identity + JWT Bearer** — user accounts, roles, and API authentication.
- **Mapster** — projection of database entities into DTOs without hand-written mappings in controllers.
- **FluentValidation** — validation of incoming commands before business logic is executed.
- **Serilog + Seq** — centralized structured logging; the compose file starts Seq on port `5341`.

## Data model

```mermaid
erDiagram
    APPLICATION_USER {
        uuid Id PK
        string Email
        string UserName
    }

    HALL {
        uuid Id PK
        string Name
        int Capacity
        decimal HourPrice
    }

    EXTRA {
        uuid Id PK
        string Name
    }

    HALL_EXTRA_PRICE {
        uuid Id PK
        uuid HallId FK
        uuid ExtraId FK
        decimal Price
    }

    BOOKING_HALL {
        uuid Id PK
        uuid UserId FK
        uuid HallId FK
        date Date
        time StartTime
        time EndTime
        decimal TotalPrice
    }

    BOOKING_EXTRA {
        uuid BookingHallId FK
        uuid HallExtraPriceId FK
    }

    RATE_RULE {
        uuid Id PK
        string Name
        time StartTime
        time EndTime
        decimal Multiplier
    }

    APPLICATION_USER ||--o{ BOOKING_HALL : creates
    HALL ||--o{ BOOKING_HALL : reserved_for

    HALL ||--o{ HALL_EXTRA_PRICE : offers
    EXTRA ||--o{ HALL_EXTRA_PRICE : configured_as

    BOOKING_HALL ||--o{ BOOKING_EXTRA : includes
    HALL_EXTRA_PRICE ||--o{ BOOKING_EXTRA : selected_at_price
```

## Price calculation

For a booking lasting `D` minutes, the base amount is:

```text
(hourly rate / 60) × D
+ selected service prices
+ sum of time-based rate adjustments
```

For each rate rule, the system finds the overlap between the booking interval and the rule’s time window. The price of the overlapping minutes is multiplied by `Multiplier` and added to the base amount. For example, `0.15` adds 15% for the overlapping minutes, while `-0.10` applies a 10% discount.

## API

The base URL is the address where the application is running. In Development, interactive API documentation is available at `/swagger`.

| Route | Operation | Access | Purpose |
| --- | --- | --- | --- |
| `POST /Identity/register` | Register | Public | Create a customer account and receive a token. |
| `POST /Identity/login` | Sign in | Public | Receive a JWT. |
| `GET /api/Halls` | List halls | Public | Parameters: `page`, `perPage`, `capacity`, `date`, `startTime`, `endTime`, `services`. |
| `GET /api/Halls/{id}` | Get hall | Public | Retrieve a hall card. |
| `GET /api/Halls/{hallId}/services` | Hall services | Public | Retrieve available services and their prices. |
| `POST`, `PUT`, `DELETE /api/Halls` | Manage halls | `Admin` | Create, update, or delete a hall. |
| `GET /api/Extras` | List services | Public | Retrieve the service catalogue. |
| `POST`, `PUT`, `DELETE /api/Extras` | Manage services | `Admin` | Create, update, or delete a service. |
| `POST /api/Booking` | Create booking | `User` | Book a hall and receive the final price. |
| `GET /Report/summary` | Summary report | `Admin` | Period parameters: `from`, `to`. |
| `GET /Report/halls` | Hall report | `Admin` | Period parameters: `from`, `to`. |

Pass the following header to protected endpoints:

```http
Authorization: Bearer <JWT>
```

## Local setup

### Requirements

- .NET SDK 10;
- PostgreSQL accessible through the configured connection string;
- Docker — optional, required only for Seq.

### Configuration and startup

1. Set valid `ConnectionStrings:Default` and `Jwt:Secret` values in `MOR.Web/appsettings.Development.json`. The repository includes a local PostgreSQL configuration for database `mor`, user `postgres`, and password `postgres`.
2. Apply database migrations:

   ```powershell
   dotnet ef database update --project .\MOR.Infrastructure --startup-project .\MOR.Web
   ```

3. Optionally start Seq:

   ```powershell
   docker compose up -d
   ```

4. Start the API:

   ```powershell
   dotnet run --project .\MOR.Web
   ```

In the `Development` environment, the application automatically creates roles, a system user, and sample halls, services, and rate rules. Swagger UI is available at the URL printed by `dotnet run`, followed by `/swagger`.

## Quality checks

Run the unit tests:

```powershell
dotnet test .\MOR.Tests
```

## Current limitations

The following items should be addressed before production use:

- The availability check in `BookingService` currently checks time overlaps without filtering by date and uses an inverted condition. This does not match the rule correctly implemented by the hall-search filter and should be fixed before production use.
- The service filter in hall search verifies that a hall provides **at least one** selected service rather than the complete set. The query should be changed if the business rule requires every requested service.
- There is no API for managing `RateRule`, cancelling or changing a booking, or listing a customer’s bookings.
- The JWT secret and system-user password are stored in source configuration. In production, they should be supplied by secure secret storage or environment variables.
- Concurrent booking requests for the same time interval require a transaction strategy or a database-level constraint.
