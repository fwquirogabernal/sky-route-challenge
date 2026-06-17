# SkyRoute — Flight Search & Booking

A small but production-shaped slice of a flight aggregator: search flights across multiple
airline providers, compare per-provider prices, and book a selected flight.

**Stack:** Angular 22 (frontend) + .NET 10 (backend). Monorepo.

```
sky-route-challenge/
├─ backend/    .NET 10 API — CQRS (MediatR), FluentValidation, clean layering + anti-corruption layer
├─ frontend/   Angular 22 SPA — standalone + signals, clean architecture (domain/application/infra/features)
├─ specs/      the challenge brief
├─ run.ps1     one-command launcher for both apps (Windows PowerShell)
└─ test.ps1    runs the full backend + frontend test suite
```

See [`backend/README.md`](backend/README.md) and [`frontend/README.md`](frontend/README.md) for
per-app architecture detail.

---

## Prerequisites

- **.NET SDK 10**
- **Node.js ≥ 22.22.3** (or ≥ 24.15) and **Angular CLI 22** (`npm i -g @angular/cli`)

## Run it locally

### Quick start (one command) — Windows PowerShell

```powershell
./run.ps1
```

`run.ps1` runs pre-flight checks (dotnet, Node version), installs frontend deps on first run, and
launches **both** services — backend on http://localhost:5080 and frontend on http://localhost:4200,
each in its own window. Press **Ctrl+C** in the launcher to stop everything.

```powershell
./run.ps1 -Backend     # API only
./run.ps1 -Frontend    # frontend only
```

> If `node` is too old, run `nvm use 24` first (Angular CLI 22 needs Node ≥ 22.22.3).

### Manual (two terminals)

Start the backend first.

**1. Backend — http://localhost:5080**

```bash
cd backend
dotnet run --project src/SkyRoute.Api
```

OpenAPI at `http://localhost:5080/openapi/v1.json`. CORS is open to the frontend at `:4200`.

**2. Frontend — http://localhost:4200**

```bash
cd frontend
npm install        # first time only
npm start          # ng serve
```

Open http://localhost:4200. The SPA calls the backend at `http://localhost:5080`
(set per build in `frontend/src/environments/`, provided via the `API_BASE_URL` token).

## Test

### Quick (one command) — Windows PowerShell

```powershell
./test.ps1             # backend + frontend; non-zero exit if anything fails
./test.ps1 -Backend    # backend only
./test.ps1 -Frontend   # frontend only
```

### Manual

```bash
# backend (40 tests)
dotnet test backend/SkyRoute.slnx

# frontend (16 tests — Vitest + jsdom, no browser needed)
cd frontend && npm test
```

---

## Architecture at a glance

Both apps follow the same clean-architecture spine: **a pure domain at the center, ports as
abstractions, adapters at the edges, dependencies pointing inward.**

**Backend** (`Domain ← Application ← {Integration, Infrastructure} ← Api`)
- Business rules (pricing per provider, domestic/international document rule, money) live in a
  dependency-free **Domain**.
- **Application** holds CQRS handlers (MediatR), the `IFlightProvider`/`IBookingRepository` ports,
  and FluentValidation validators run through a pipeline behavior.
- **Integration** is an anti-corruption layer: one folder per airline (GlobalAir, BudgetWings) with
  its own wire DTOs + client + mapper. Mock clients today; swap for `HttpClient` to go live.
- **Api** exposes minimal-API endpoints and maps DTOs ↔ commands/queries.

**Frontend** (`domain ← application ← infrastructure`, consumed by `features`)
- **domain**: framework-agnostic models + the pure client-side sort.
- **application**: gateway ports + signal stores (search/booking/selection state).
- **infrastructure**: HTTP adapters implementing the gateways.
- **features**: standalone, signal-based, lazy-loaded pages (search, booking) with dumb child
  components and reactive forms.

### Notable behaviors required by the brief
- **Total vs per-passenger price** — both computed server-side and shown distinctly in results and
  the booking breakdown.
- **Client-side sorting** — results are fetched once; re-sorting (price ↑/↓, duration, departure) is
  a pure `computed()` with no extra API call.
- **Document rule** — international journeys ask for a **Passport** (6–9 alphanumeric), domestic for a
  **National ID** (5–12); label *and* validation switch by route, enforced on both ends.
- Loading and empty states on search.

---

## Trade-offs & known limitations

- **Booking trusts the client-submitted offer.** Mock providers don't persist generated offers, so
  the booking request echoes the selected flight (incl. price). Production would re-price/verify
  server-side against a cached or re-fetched offer.
- **In-memory persistence** — bookings live for the backend process lifetime only.
- **No HTTP resilience yet** — when the mock clients become real `HttpClient` calls, add
  timeout/retry/circuit-breaker (Polly) inside each Integration client.
- **MediatR 14 is commercially licensed** (dev warning on boot; paid key for production).
- **FluentAssertions pinned to 7.2.2** (last free version; v8+ is paid).
- Mock flight data is deterministic per search but is not a real airline schedule.
- No deployment — local only, per the brief.
