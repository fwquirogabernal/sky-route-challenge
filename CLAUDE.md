# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

SkyRoute — a flight search & booking slice (hiring challenge). Aggregates mocked airline
providers, prices each provider's offers by its own rule, and books a selected flight.
Spec: `specs/requirment.md`. Stack: **Angular 22 (`frontend/`) + .NET 10 (`backend/`)**, monorepo.
Backend listens on `http://localhost:5080`; the frontend dev server on `:4200` calls it (CORS open).

## Frontend (`frontend/`)

Angular 22, standalone + signals, clean architecture (`core/{domain,application,infrastructure}` +
`features` + `shared`). Requires **Node ≥ 22.22.3** (CLI 22) — this machine uses nvm; `nvm use 24`.

```bash
cd frontend
npm start          # ng serve → http://localhost:4200 (needs backend on :5080)
npm test           # Vitest + jsdom, no browser
npm run build
```

- Components depend on gateway **ports** (`FlightGateway`/`BookingGateway`), bound to HTTP adapters
  in `src/app/app.config.ts`. Backend URL comes from `src/environments/environment*.ts` via the
  `API_BASE_URL` token (dev → `localhost:5080`; prod placeholder), swapped by `fileReplacements`.
- State in signal stores (`search.store`, `booking.store`, `selection.store`); **sorting is a
  `computed()`** (no API call on re-sort). Features are lazy-loaded via `loadComponent`.
- See `frontend/README.md` for the full layout. Use `npx ng generate ...` for new artifacts;
  v22 file convention omits the `.component`/`.service` suffix.

## Commands

The solution is `backend/SkyRoute.slnx`. From the **repo root** pass the path explicitly;
running bare `dotnet test`/`build` from the root fails with `MSB1003` (no project found).

```bash
dotnet test backend/SkyRoute.slnx  # build + run all tests from repo root (canonical)
dotnet build backend/SkyRoute.slnx # build whole solution from repo root
```

Or run from inside `backend/` where the `.slnx` is discovered automatically:

```bash
cd backend
dotnet build                       # build whole solution
dotnet test                        # run all test projects
dotnet test tests/SkyRoute.Domain.Tests        # one test project
dotnet test --filter "FullyQualifiedName~PricingStrategyTests"   # one class
dotnet test --filter "DisplayName~floor"                          # one test by name
dotnet run --project src/SkyRoute.Api          # run API (https + http)
dotnet run --project src/SkyRoute.Api --urls http://localhost:5080   # http only (no cert prompt)
```

API in Development exposes OpenAPI at `/openapi/v1.json`. CORS allows `http://localhost:4200` (Angular dev server).

## Architecture

Clean/onion layering with CQRS via MediatR. Dependencies point inward — **Domain has no
dependencies**; Api is the composition root.

```
Api ──> Application ──> Domain
 ├────> Integration ──> Application, Domain     (external airline comms / anti-corruption layer)
 └────> Infrastructure ──> Application, Domain  (persistence only)
```

- **`SkyRoute.Domain`** — entities, value objects, business rules. No framework refs.
  - `Money` is a `decimal`-backed value object; never use `double` for prices. Rounding is
    `MidpointRounding.AwayFromZero`.
  - Pricing rules live here as `IPricingStrategy` implementations (`GlobalAirPricingStrategy`,
    `BudgetWingsPricingStrategy`) so they are unit-testable in isolation.
  - `Route` encapsulates the domestic/international rule: different `Airport.Country` ⇒
    international ⇒ `TravelDocumentType.Passport`; same country ⇒ `NationalId`.
  - `AirportCatalog` is the hardcoded **single source of truth** for airports (served via
    `GET /api/airports`) so the dropdown and the intl classification cannot drift.
- **`SkyRoute.Application`** — CQRS handlers, ports, validators.
  - One folder per feature: `Flights/SearchFlights`, `Bookings/CreateBooking` (query/command +
    handler + validator + result colocated).
  - Ports: `IFlightProvider` (one per airline), `IBookingRepository`. The ports **live here**;
    do not move them into Integration/Infrastructure (that would invert the dependency).
  - FluentValidation runs through a MediatR `ValidationBehavior` pipeline — handlers assume
    valid input. Add validators as `AbstractValidator<TRequest>`; they're auto-registered.
- **`SkyRoute.Integration`** — external airline communication, as an **anti-corruption layer**.
  One folder per provider (`GlobalAir/`, `BudgetWings/`), each with its own:
  - `*Contracts` — the provider's wire DTOs (deliberately different shapes: GlobalAir uses ISO
    time strings + textual cabin; BudgetWings uses epoch seconds + minutes + numeric cabin codes).
    These never leak past the folder.
  - `*Client` (`IGlobalAirClient` + `MockGlobalAirClient`) — the transport. Mock today; swap for an
    `HttpClient`-backed impl (`AddHttpClient`) to go live, nothing else changes.
  - `*Mapper` — maps the wire DTO → domain `FlightOffer`, applying the provider's `IPricingStrategy`.
  - `*Provider : IFlightProvider` — the adapter that orchestrates request→client→map.
  - `Abstractions/MockScheduleGenerator` produces **deterministic** neutral flight seeds (same
    criteria ⇒ same flights) that each mock client projects into its own DTO shape.
- **`SkyRoute.Infrastructure`** — internal infrastructure only: the in-memory booking store.
- **`SkyRoute.Api`** — minimal-API endpoints (`Endpoints/`), request/response DTOs +
  `ContractMapping` (`Contracts/`). Domain/Application types are never returned directly.

### Adding a new airline provider (the main extensibility point)
1. Add an `IPricingStrategy` in Domain if its pricing differs.
2. In `SkyRoute.Integration`, add a folder with Contracts + Client + Mapper + `IFlightProvider` adapter.
3. Register the client + provider in `Integration/DependencyInjection.cs` (`AddIntegration`). Search
   aggregation (`SearchFlightsHandler` fans out to all `IFlightProvider`s) picks it up — no handler changes.

## Conventions & gotchas

- **MediatR 14 is commercially licensed** (Lucky Penny). It logs a license warning on boot and
  is free for dev/testing; production requires a paid key. Chosen deliberately for this challenge.
- **FluentAssertions is pinned to 7.2.2** in test projects — v8+ is paid. Do not bump it.
- Enums serialize as strings over the wire (`JsonStringEnumConverter`), e.g. `"Economy"`, `"Passport"`.
- Prices are computed server-side and returned as `{ amount, currency }`; results carry both
  `pricePerPassenger` and `totalPrice` (perPassenger × passengers). The frontend must not recompute.
- Sorting is a **frontend** concern — the search endpoint returns offers unsorted by design.
- Time is injected via `TimeProvider` (never `DateTime.Now` directly) so date validation is testable.
- Tests: xUnit + FluentAssertions + NSubstitute. Each `src/X` has a mirror `tests/X.Tests`.
- Booking trade-off: the client echoes the selected offer back to `POST /api/bookings` (mock
  providers don't persist offers), so the server currently trusts the submitted price.
