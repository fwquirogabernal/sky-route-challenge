# SkyRoute — Frontend

Angular 22 SPA for flight search & booking. Standalone components, signals, reactive forms,
lazy-loaded features, and a clean-architecture layering that mirrors the backend.

## Run

```bash
npm install      # first time
npm start        # ng serve → http://localhost:4200
```

Requires the backend running at `http://localhost:5080` (see `../backend`). The base URL comes from
`src/environments/environment*.ts` (per build configuration) and is provided through the
`API_BASE_URL` injection token in `src/app/app.config.ts`:

- `environment.development.ts` → `http://localhost:5080` (used by `ng serve` / `npm start`)
- `environment.ts` → production placeholder; set the real origin at deploy time

The swap is wired via `fileReplacements` in `angular.json` (development configuration).

## Test / build

```bash
npm test         # Vitest + jsdom (no browser)
npm run build    # production build
```

## Architecture

Dependencies point inward: **domain ← application ← infrastructure**, all consumed by **features**.
The UI never talks to `HttpClient` directly — it depends on gateway *ports*, bound to HTTP
*adapters* in `app.config.ts`.

```
src/app/
├─ core/
│  ├─ domain/            framework-agnostic models + pure logic
│  │   ├─ models/        flight.models.ts, booking.models.ts
│  │   └─ flight-sorting.ts   pure, immutable client-side sort
│  ├─ application/       use-case layer
│  │   ├─ ports/         FlightGateway, BookingGateway (abstract = DI tokens)
│  │   ├─ search.store.ts     signals: status, offers, sort (computed), airports
│  │   ├─ booking.store.ts    signals: submit status, confirmation
│  │   ├─ selection.store.ts  selected flight + route context
│  │   └─ api.config.ts       API_BASE_URL token
│  └─ infrastructure/    adapters implementing the ports
│      └─ http/          FlightHttpGateway, BookingHttpGateway + DTOs/mappers
├─ features/
│  ├─ flight-search/     search-page (smart) · search-form · flight-results (dumb)
│  └─ booking/           booking-page (smart) · passenger-form (dumb)
└─ shared/
   └─ pipes/             duration.pipe.ts
```

### Key decisions

- **Ports & adapters.** Components/stores depend on `FlightGateway`/`BookingGateway` (abstract
  classes). The HTTP implementations are bound in `app.config.ts`, so the data source is swappable
  and components are trivially testable with a fake gateway.
- **Signals for state.** Stores expose readonly signals; derived state (sorted offers, empty state)
  is `computed()`. No NgRx needed for this scope.
- **Client-side sorting.** `SearchStore.sortedOffers` is a `computed()` over the fetched offers and
  the current sort option — changing sort triggers **no** API call (per the brief).
- **Route-driven document rule.** `passenger-form` swaps the document label *and* its validator
  (Passport 6–9 / National ID 5–12) based on the `requiredDocument` the search response returned.
- **Smart/dumb split.** Pages orchestrate stores and routing; child components are presentational
  with `input()`/`output()` and `OnPush`.
- **Lazy features.** Both pages are `loadComponent`-routed, producing separate bundles.
- **Compare.** Users tick up to 3 flights (`CompareStore`) and open a side-by-side panel that
  highlights the winner per metric (cheapest / fastest / earliest) via the pure
  `bestOffers()` domain helper. Comparing is exploratory and kept separate from the booking selection.

### Flow

`search-page` → `SearchStore.search()` → results (sortable, with optional **Compare**) → user
selects (from a row or the compare panel) → `SelectionStore` → navigate to `booking-page` →
`passenger-form` → `BookingStore.confirm()` → reference shown.
