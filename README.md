# AdCollectorPro

AdCollectorPro is a full-stack platform for discovering **potentially winning ad creatives** on Meta (Facebook/Instagram). Point it at a Page or advertiser, and it collects that advertiser's active ads from the Meta Ad Library, scores each creative by how long it has been running (a strong signal of ad performance), and surfaces the top performers for review, download, and bookmarking.

## Architecture

The backend follows a **Clean Architecture** layout with strict dependency direction (API → Application → Domain, Infrastructure → Application/Domain):

```
AdCollectorPro.Domain          Entities & enums — no external dependencies
AdCollectorPro.Application     Use cases, DTOs, interfaces (ports), business rules
AdCollectorPro.Infrastructure  EF Core persistence, Meta Graph API / Apify providers, media download
AdCollectorPro.API             Minimal API endpoints, composition root (Program.cs)
AdCollectorPro.Application.Tests   xUnit + FluentAssertions unit tests
frontend/                      Angular SPA
```

### Backend — .NET 10

- **ASP.NET Core Minimal APIs** for HTTP endpoints (`/api/searches`, `/api/ads`)
- **Entity Framework Core** (SQL Server) for persistence, with migrations under `AdCollectorPro.Infrastructure/Persistence/Migrations`
- **FluentValidation** for request validation
- **Mapster** for object mapping
- **Serilog** for structured logging
- **Swashbuckle / OpenAPI** for API documentation
- Pluggable ad data providers behind `IAdDataProvider`:
  - **Meta Ad Library (Graph API)** — the primary provider
  - **Apify** — an alternative scraping-based provider
  - **Mock provider** — for local development without external credentials

### Frontend — Angular 22

- Standalone components, feature-folder structure (`core/`, `features/`, `shared/`)
- Tailwind CSS for styling
- Vitest for unit testing

## Key Features

- **Search & Collect** — kick off a search for a Meta Page/advertiser and country scope; ads are collected via the configured provider and cached to reduce duplicate API calls (`SearchCache:TtlHours`).
- **Winning Score ranking** — every collected ad is scored using a weighted combination of run duration and a scale proxy, configurable via `WinningScore` settings, to surface creatives most likely to be winners.
- **Saved creatives** — bookmark/unbookmark ads for later review (idempotent save/unsave).
- **Media download** — download an ad's creative (image or video) directly as an attachment.
- **CSV/JSON export** — export every qualifying ad from a search job.
- **Job status tracking** — poll a search job's status and retrieve its results once complete.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v20+) and npm
- SQL Server (LocalDB, Express, or full) — or use the mock ad data provider to skip external dependencies entirely

### Backend setup

```bash
cd AdCollectorPro.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=AdCollectorPro;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet ef database update --project ../AdCollectorPro.Infrastructure --startup-project .
dotnet run
```

Configure the ad data provider in `appsettings.Development.json` (git-ignored — create it locally):

```json
{
  "AdDataProvider": { "Provider": "MetaAdLibrary" },
  "MetaAdLibrary": { "AccessToken": "<your-meta-graph-api-token>" }
}
```

Set `AdDataProvider:Provider` to `Mock` to develop without any external API credentials.

### Frontend setup

```bash
cd frontend
npm install
npm start
```

The Angular dev server proxies to the API; update `frontend/src/environments` if your API runs on a different port.

### Running tests

```bash
# Backend
dotnet test

# Frontend
cd frontend
npm test
```

## Project Structure Reference

| Layer | Highlights |
|---|---|
| `AdCollectorPro.Domain` | `Ad`, `Advertiser`, `SearchJob`, `SavedCreative`, `Enums` |
| `AdCollectorPro.Application` | `Searches/` (orchestration, ranking, CSV export), `Ads/` (saved creatives), `WinningScoreCalculator` |
| `AdCollectorPro.Infrastructure` | `Persistence/` (EF Core, repositories, migrations), `Services/MetaAdLibrary`, `Services/Apify`, `MediaDownloadService` |
| `AdCollectorPro.API` | `Endpoints/SearchEndpoints.cs`, `Endpoints/AdEndpoints.cs`, `Program.cs` |
| `frontend/src/app` | `core/` (services, models, i18n), `features/search`, `features/saved`, `shared/components` |

## License

Proprietary — all rights reserved.
