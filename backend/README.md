# SkyRoute — Backend

Flight search & booking API for the SkyRoute challenge.
**.NET 10 · CQRS (MediatR) · FluentValidation · Clean/onion layering + an anti-corruption layer for external airlines.**
Brief: `../specs/requirment.md`.

---

## Run

```bash
cd backend
dotnet run --project src/SkyRoute.Api --urls http://localhost:5080
```

- OpenAPI (Development): `http://localhost:5080/openapi/v1.json`
- CORS open to the Angular dev server at `http://localhost:4200`.

## Test

```bash
cd backend && dotnet test          # from backend/ the .slnx is auto-discovered
# or, from the repo root:
dotnet test backend/SkyRoute.slnx
```

> Running bare `dotnet test` from the **repo root** fails with `MSB1003` — the solution lives in `backend/`, so pass the path.

---

## Architecture

### Goals it's built around

1. **Onboarding new airline providers must be cheap** (the spec calls this out explicitly).
2. **Money/pricing correctness** — per-provider rules, total vs per-passenger.
3. **Domestic vs international** drives the travel-document rule end to end.
4. **Testability** — business rules unit-tested without I/O or a web host.

### The dependency rule

Dependencies point **inward**. Domain is the center and references nothing; the API is the only
composition root. Outer layers depend on inner layers, never the reverse — achieved by keeping the
**ports** (`IFlightProvider`, `IBookingRepository`) in Application and the **adapters** in the outer
layers.

```
            ┌─────────────────────────── SkyRoute.Api ───────────────────────────┐
            │  minimal-API endpoints · request/response DTOs · DI composition     │
            └───────┬───────────────────────┬───────────────────────────┬────────┘
                    │                        │                           │
                    ▼                        ▼                           ▼
        SkyRoute.Application      SkyRoute.Integration         SkyRoute.Infrastructure
        CQRS handlers, ports,     external airline comms        persistence
        validators, pipeline      (anti-corruption layer)       (in-memory bookings)
                    │                        │                           │
                    └────────────┬───────────┴───────────────┬──────────┘
                                 ▼                            ▼
                          SkyRoute.Domain  (entities, value objects, business rules — no deps)
```

| Project | Depends on | Responsibility |
|---------|-----------|----------------|
| **SkyRoute.Domain** | — | Entities, value objects, business rules. `Money` (decimal VO), `IPricingStrategy` + per-provider rules, `Route` (domestic/intl), `AirportCatalog`, `Booking`. |
| **SkyRoute.Application** | Domain | CQRS handlers (MediatR), **ports** `IFlightProvider`/`IBookingRepository`, FluentValidation validators + `ValidationBehavior` pipeline. One folder per feature. |
| **SkyRoute.Integration** | Application, Domain | External airline communication as an **anti-corruption layer**. One folder per provider: wire DTOs + Client (transport) + Mapper (ACL) + `IFlightProvider` adapter. |
| **SkyRoute.Infrastructure** | Application, Domain | Internal infrastructure: in-memory booking store. |
| **SkyRoute.Api** | Application, Integration, Infrastructure | HTTP edge: endpoints, DTO ↔ command/query mapping, exception handling, DI wiring. |

### Project layout

```
backend/
├─ SkyRoute.slnx
├─ src/
│  ├─ SkyRoute.Domain/
│  │  ├─ Common/        Money (decimal value object)
│  │  ├─ Airports/      Airport, AirportCatalog (single source of truth)
│  │  ├─ Flights/       Route (intl rule), FlightOffer, CabinClass, TravelDocumentType
│  │  ├─ Pricing/       IPricingStrategy, GlobalAir/BudgetWings strategies
│  │  └─ Bookings/      Booking, Passenger, BookingReference
│  ├─ SkyRoute.Application/
│  │  ├─ Abstractions/  IFlightProvider, IBookingRepository (ports)
│  │  ├─ Common/Behaviors/  ValidationBehavior (MediatR pipeline)
│  │  ├─ Flights/SearchFlights/   Query + Handler + Validator + Result
│  │  ├─ Bookings/CreateBooking/  Command + Handler + Validator + Result
│  │  └─ DependencyInjection.cs   AddApplication()
│  ├─ SkyRoute.Integration/
│  │  ├─ Abstractions/  MockScheduleGenerator (deterministic seeds), CabinFare
│  │  ├─ GlobalAir/     Contracts(DTO) · Cabin · Client · Mapper · Provider
│  │  ├─ BudgetWings/   Contracts(DTO) · Cabin · Client · Mapper · Provider
│  │  └─ DependencyInjection.cs   AddIntegration()
│  ├─ SkyRoute.Infrastructure/
│  │  ├─ Bookings/      InMemoryBookingRepository
│  │  └─ DependencyInjection.cs   AddInfrastructure()
│  └─ SkyRoute.Api/
│     ├─ Endpoints/     FlightEndpoints, BookingEndpoints
│     ├─ Contracts/     request/response DTOs + ContractMapping
│     ├─ Common/        ValidationExceptionHandler (→ RFC7807 400)
│     └─ Program.cs     composition root
└─ tests/   one mirror project per src project (xUnit + FluentAssertions + NSubstitute)
```

---

## How a request flows

### Flight search — `POST /api/flights/search`

```
HTTP request
  → FlightEndpoints           map SearchFlightsRequest → SearchFlightsQuery, ISender.Send(...)
  → ValidationBehavior        run SearchFlightsValidator (airports exist, date ≥ today, pax 1..9)
  → SearchFlightsHandler      resolve Route, fan out to every IFlightProvider in parallel
        ├─ GlobalAirProvider  → request → MockGlobalAirClient → GlobalAirFlightDto[] → GlobalAirMapper
        └─ BudgetWingsProvider→ request → MockBudgetWingsClient → BudgetWingsFareDto[] → BudgetWingsMapper
                                 (each mapper applies that provider's IPricingStrategy)
  → merge offers, attach IsInternational + RequiredDocument
  → ContractMapping → SearchFlightsResponse (offers carry pricePerPassenger AND totalPrice)
```

The handler depends only on `IEnumerable<IFlightProvider>`, so it never names a concrete airline.
Results are returned **unsorted** — sorting is a frontend concern (no API call on re-sort).

### Booking — `POST /api/bookings`

```
HTTP request
  → BookingEndpoints          map CreateBookingRequest → CreateBookingCommand
  → ValidationBehavior        CreateBookingValidator picks Passport vs National ID by route country
  → CreateBookingHandler      rebuild the offer, Booking.Create(...) (generates SR-XXXXXX), persist
  → CreateBookingResponse     { reference, totalPrice, passengers }
```

---

## Patterns & where they live

| Pattern | Where | Why |
|---------|-------|-----|
| **CQRS + mediator** | Application (MediatR) | Each use case is an isolated `IRequest` + handler; thin endpoints. |
| **Ports & adapters (hexagonal)** | `IFlightProvider`/`IBookingRepository` in Application; adapters in Integration/Infrastructure | Inner layers depend on abstractions; I/O is swappable. |
| **Anti-corruption layer** | Integration mappers | Airline wire shapes are translated to our domain and never leak inward. |
| **Strategy** | Domain `IPricingStrategy` | Per-provider pricing as pure, unit-testable rules. |
| **Value object** | Domain `Money`, `Route`, `BookingReference` | Encapsulate rules (rounding, intl detection) and invariants. |
| **Pipeline behavior** | Application `ValidationBehavior` | Cross-cutting validation runs before every handler. |

### Key decisions

- **External comms isolated as an anti-corruption layer.** The two providers use deliberately
  different wire shapes (GlobalAir: ISO time strings + textual cabin; BudgetWings: epoch seconds +
  minutes + numeric cabin codes); the mappers absorb that. Going live = replacing a `Mock*Client`
  with an `HttpClient`-backed one (`AddHttpClient`) — ports, handlers and mappers are untouched.
- **Adding an airline (open/closed):** new folder in Integration (Contracts + Client + Mapper +
  `IFlightProvider`) + one block in `AddIntegration`. Search aggregation picks it up automatically.
- **Pricing in the domain, as strategies.** GlobalAir = base + 15% fuel, round 2dp.
  BudgetWings = base − 10% (on base only), floor $29.99. Pure and unit-tested.
- **Money as `decimal`** in a value object, rounding away-from-zero. Never `double`.
- **Single source of truth for airports.** `AirportCatalog` (Domain) backs both `GET /api/airports`
  and the domestic/international detection, so the dropdown and document rule can't drift.
- **Document rule in the domain.** Different countries ⇒ international ⇒ Passport; same country ⇒
  National ID. `Route.RequiredDocument` decides it; `CreateBookingValidator` enforces the format.
- **Validation via MediatR pipeline.** Failures become an RFC7807 `ValidationProblemDetails`
  (HTTP 400) through an `IExceptionHandler`. Handlers assume valid input.
- **Time via `TimeProvider`** (never `DateTime.Now`) so date validation is deterministic in tests.

---

## API surface

| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/api/airports` | Airports for the search dropdowns. |
| POST | `/api/flights/search` | Search across all providers. Returns offers + `isInternational` + `requiredDocument`. |
| POST | `/api/bookings` | Confirm a booking, returns a reference like `SR-AB12CD`. |
| GET | `/api/bookings/{reference}` | Retrieve a booking. |

Enums serialize as strings (`"Economy"`, `"Passport"`). Prices return as `{ amount, currency }`
with both `pricePerPassenger` and `totalPrice` (= per-passenger × passengers), computed server-side.

---

## Testing strategy

Each `src/X` has a mirror `tests/X.Tests` (xUnit + FluentAssertions 7.2.2 + NSubstitute). **40 tests**:

- **Domain** — pricing rules (incl. the $29.99 floor and rounding), `Route` intl detection, `Booking` invariants.
- **Application** — validators (incl. Passport vs National ID), search fan-out/merge with substituted providers.
- **Integration** — provider adapters end-to-end through their mock clients: mapping, determinism, pricing applied.
- **Infrastructure** — in-memory booking repository round-trip.

---

## Known limitations / trade-offs

- **Booking trusts the client-submitted offer.** Mock providers don't persist generated offers, so
  the booking request echoes the selected flight (incl. price). Production would re-price/verify
  server-side against a cached or re-fetched offer.
- **In-memory persistence.** Bookings live for the process lifetime only.
- **No resilience yet.** Real `HttpClient` clients should add timeout/retry/circuit-breaker (Polly),
  isolated inside each Integration client.
- **MediatR 14 is commercially licensed** (logs a dev warning; needs a paid key in production).
- **FluentAssertions pinned to 7.2.2** (last free version; v8+ is paid).
- Mock flight data is deterministic per search but is not a real airline schedule.
