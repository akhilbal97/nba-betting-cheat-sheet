# NBA Betting Cheat Sheet

A fast, data-driven research platform for NBA bettors. **Research, not picks.**

Spend 2 minutes on our site instead of 30 minutes browsing Reddit, ESPN, X, injury reports, and statistics websites.

## Philosophy

This is **not** a sportsbook, gambling site, or AI picks website. We summarize everything important before you place a bet—without recommending one.

## Tech Stack

| Layer | Technology |
|-------|------------|
| Frontend | Angular, TailwindCSS, Angular Material |
| Backend | ASP.NET Core Web API (.NET 10) |
| Database | PostgreSQL + Entity Framework Core |
| External Data | BallDontLie API (games/stats), The Odds API (lines — phase 2) |
| AI | OpenAI Responses API (phase 2) |
| Hosting | Docker |

## Architecture

We use a **modular monolith** with **Clean Architecture**—one deployable API with clear layer boundaries, without microservice overhead.

```
src/
├── NbaBettingCheatSheet.Api/           # REST controllers, DI root, Swagger, CORS
├── NbaBettingCheatSheet.Application/   # Services, DTOs, interfaces, mappers
├── NbaBettingCheatSheet.Domain/        # Entities, enums (no external dependencies)
└── NbaBettingCheatSheet.Infrastructure/# EF Core, repositories, HTTP clients, sync jobs
frontend/
└── nba-betting-cheat-sheet/            # Angular SPA
docker/
├── docker-compose.yml                  # PostgreSQL (Redis commented for future)
└── Dockerfile.api
```

### Data Flow

1. **Sync on startup** — `GameSyncService` pulls today's games and teams from BallDontLie and upserts into PostgreSQL.
2. **Serve from DB** — `GET /api/v1/games/today` reads cached games (fast, no upstream latency per request).
3. **Eastern Time** — All "today" queries use `America/New_York` to match the NBA schedule.

### External API Strategy

| Source | Purpose |
|--------|---------|
| BallDontLie | Teams, games, player stats |
| The Odds API | Spreads, O/U, moneylines (stub wired; sync in phase 2) |
| OpenAI | AI betting summaries (phase 2) |

### Why store in PostgreSQL instead of live proxying?

- Cheat sheet pages need joins across teams, odds, injuries, and AI summaries.
- Background sync decouples user latency from third-party rate limits.
- We control today's slate even when upstream APIs are slow.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Node.js 20+
- Docker Desktop (for PostgreSQL)

### 1. Start PostgreSQL

```powershell
docker compose -f docker/docker-compose.yml up -d
```

### 2. Run the API

```powershell
cd src/NbaBettingCheatSheet.Api
dotnet run
```

OpenAPI: `http://localhost:5046/openapi/v1.json` (Development)

Health check: `GET /health`

Sync today's games manually: `POST /api/v1/admin/sync/today`

Seed sample games (Development only): `POST /api/v1/admin/seed/sample`

> BallDontLie requires a free API key from https://app.balldontlie.io — set `BallDontLie__ApiKey` in user secrets or environment variables.

### 3. Run the Frontend

```powershell
cd frontend/nba-betting-cheat-sheet
npm install
npm start
```

Open `http://localhost:4200`

## API Endpoints (Phase 1)

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/v1/games/today` | Today's NBA games (ET) |
| POST | `/api/v1/admin/sync/today` | Re-sync today's games from BallDontLie |
| POST | `/api/v1/admin/seed/sample` | Seed sample games (Development only) |
| GET | `/health` | Health check |

## Database Schema

Core tables: `teams`, `players`, `games`, `odds_snapshots`, `injuries`, `team_statistics`, `player_statistics`, `betting_trends`, `ai_summaries`, `game_news`.

Phase 1 populates `teams` and `games`. Other tables are scaffolded for future cheat sheet sections.

## License

Private — all rights reserved.
