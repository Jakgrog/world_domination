# Game Project Agent Instructions

## Project Goal
Build a **3-week, backend-focused, complete application**: a real-time territory conquest game platform inspired by classic Risk-style mechanics that demonstrates modern backend engineering skills for job opportunities.

## Current Implementation State
> Last updated: Week 1

### What is built and working
- **Game Service** — fully functional REST API with in-memory storage
  - `POST /matches` — create a match
  - `POST /matches/{id}/join` — join a match (2 players)
  - `GET /matches/{id}/state` — get current match state
  - `POST /matches/{id}/attack` — execute a dice-based attack
  - Domain: 12 territories, Risk-style dice combat, income ticks, win condition
  - Unit tested: `AttackResolverTests`, `MatchTests`

- **Auth Service** — fully functional JWT + PostgreSQL authentication
  - `POST /register` — create account (BCrypt password hashing)
  - `POST /login` — verify credentials, return signed JWT token
  - `GET /me` — protected endpoint, returns user profile from claims
  - Database: PostgreSQL via Entity Framework Core, migration applied on startup
  - Config: `JwtOptions` (key, issuer, expiry) loaded from `appsettings.json`

- **Leaderboard Service** — scaffold only (`/` and `/health` endpoints, no logic)

- **Infrastructure**
  - Docker Compose: PostgreSQL container + 3 service containers defined
  - PostgreSQL running and connected to Auth Service
  - All services Dockerized with multi-stage builds

### What is NOT built yet (Week 2+)
- Game Service: MongoDB persistence (currently in-memory, data lost on restart)
- Game Service: SignalR real-time push to frontend
- Game Service: publishes `GameFinishedEvent` to RabbitMQ
- Leaderboard Service: consumes `GameFinishedEvent`, stores rankings in PostgreSQL
- Leaderboard Service: ranking endpoints
- Auth Service: JWT validation in Game Service and Leaderboard Service (shared key not yet wired)
- React frontend
- RabbitMQ and MongoDB not yet in Docker Compose

### Key technical decisions made
- In-memory match store (`InMemoryMatchStore`) used in Game Service — to be replaced with MongoDB
- JWT key stored in `appsettings.json` — acceptable for development, must move to env var / secrets manager before going public
- Auto-migrate on startup (`db.Database.Migrate()`) used for development convenience
- All services use ASP.NET Core minimal APIs (no controllers)
- Shared event contracts in `src/shared/Shared.Contracts/` — compiled into each service separately at build time

### How to run
See the **Running the Application** section below.

## Candidate Elevator Pitch
Design and implement a distributed real-time territory strategy platform using **ASP.NET Core**, **SignalR**, **RabbitMQ**, **PostgreSQL**, **MongoDB**, **Docker**, and a minimal **React** frontend.

## Scope (3-Week Focus)
Keep gameplay intentionally simple:
- Map is split into territories with owner + unit count.
- Players receive periodic income (target design: hourly in production).
- Attacks are resolved with dice rolls (Risk-like).
- Win condition: control all territories in the match.
- Match result updates leaderboard.

Primary objective is architecture and delivery quality, not game complexity.

Implementation note for 3-week delivery:
- Use configurable "tick" duration locally (for example 60 seconds) to simulate hourly income and enable fast testing.

## Architecture (Initial)
Use 3 services:

1. **Auth Service**
- ASP.NET Core Web API
- PostgreSQL
- JWT auth
- Endpoints: register/login/profile

2. **Game Service**
- ASP.NET Core Web API + SignalR
- MongoDB for game/session state
- Handles matchmaking, territory state, income ticks, attack resolution, game progression
- Publishes `GameFinished` event to RabbitMQ

3. **Leaderboard Service**
- ASP.NET Core Web API
- PostgreSQL
- Consumes `GameFinished` events from RabbitMQ
- Stores player stats and rankings

Communication model:
- REST: command/query APIs (auth, matchmaking, leaderboard reads)
- SignalR: real-time gameplay updates
- RabbitMQ: asynchronous domain event integration

## Recommended Repo Layout
```
/src
  /services
    /AuthService
    /GameService
    /LeaderboardService
  /frontend
    /web
  /shared
    /Contracts
    /BuildingBlocks
/infra
  docker-compose.yml
  /docker
  /k8s (optional after week 3)
/docs
  architecture.md
  api.md
  events.md
README.md
```

## Delivery Plan
### Week 1: Core App + Auth
- Bootstrap solution and projects.
- Implement Auth Service with JWT + PostgreSQL.
- Implement basic Game endpoints first (can start in-memory).
- Model territory map, ownership, and basic attack endpoint with dice.
- Build minimal React UI: register/login/join match/view territory state/attack action.

### Week 2: Real-Time + Messaging
- Add SignalR hub and real-time game updates.
- Persist game state in MongoDB.
- Add income tick processing (configurable interval) and unit reinforcement.
- Add RabbitMQ integration.
- Implement Leaderboard Service consumer for `GameFinished`.

### Week 3: Production Basics
- Dockerize all services + frontend.
- Add Docker Compose for full local run.
- Add health checks, structured logging, retries, and idempotent event handling.
- Improve README and architecture documentation.

## Technical Standards
- Use clear API contracts and versioned DTOs.
- Keep domain logic out of controllers.
- Prefer async I/O end-to-end.
- Handle transient failures (broker/db) with retry + backoff.
- Ensure consumer idempotency for duplicate events.
- Add correlation IDs for request/event tracing.
- Use OpenAPI/Swagger for each API.

## Minimum Definition of Done
- End-to-end playable 1v1 territory conquest flow with real-time updates.
- Authenticated users can start/join games.
- Territory attacks resolve via dice logic and update ownership correctly.
- Income/reinforcement ticks are processed from a configurable timer.
- Game completion publishes event and updates leaderboard asynchronously.
- Full stack runs via one `docker compose up`.
- README contains architecture diagram, run steps, and API/event overview.

## Out of Scope (For First 3 Weeks)
- Complex game mechanics, animations, or advanced UI polish.
- Full Risk ruleset (alliances, cards, many players, advanced map balancing).
- Full Kubernetes production deployment.
- Multi-region cloud architecture.
- Advanced anti-cheat systems.

## Expansion After Week 3
- Add Kubernetes manifests and local Minikube deployment.
- Add Redis cache and rate limiting.
- Add OpenTelemetry + centralized logs.
- Add CI/CD pipeline (build/test/image publish/deploy).
- Add ranked matchmaking and seasonal leaderboard features.

## Running the Application

### Prerequisites
- .NET 8 SDK (`dotnet --list-sdks` should show `8.0.418`)
- Docker Desktop (for PostgreSQL and other infrastructure)

### Option A: Run services locally (recommended during development)

**Step 1: Start infrastructure (PostgreSQL)**
```
docker compose -f infra/docker-compose.yml up postgres -d
```

**Step 2: Run a service**
```
dotnet run --project src/services/AuthService/AuthService.Api
dotnet run --project src/services/GameService/GameService.Api
dotnet run --project src/services/LeaderboardService/LeaderboardService.Api
```

**Swagger UI (API testing)**
| Service | URL |
|---|---|
| Auth Service | http://localhost:5234/swagger |
| Game Service | http://localhost:5025/swagger |
| Leaderboard Service | http://localhost:5291/swagger |

Exact ports are defined in each service's `Properties/launchSettings.json`.

**Run tests**
```
dotnet test
```

**Build the full solution**
```
dotnet build
```

### Option B: Run everything via Docker Compose

```
docker compose -f infra/docker-compose.yml up --build
```

This builds all service images and starts them alongside PostgreSQL.

| Service | URL |
|---|---|
| Auth Service | http://localhost:5001/swagger |
| Game Service | http://localhost:5000/swagger |
| Leaderboard Service | http://localhost:5002/swagger |

Note: Swagger UI is only available when `ASPNETCORE_ENVIRONMENT=Development`. In Docker it defaults to Production, so Swagger is disabled unless you add `-e ASPNETCORE_ENVIRONMENT=Development` to the service in docker-compose.yml.

### Current Auth Service flow (end-to-end test)
1. Start PostgreSQL and the Auth Service (Option A above)
2. Open Swagger at http://localhost:5234/swagger
3. `POST /register` — body: `{"username": "alice", "password": "secret123"}`
4. `POST /login` — same body, get a JWT token back
5. Click **Authorize** in Swagger, enter `Bearer <token>`
6. `GET /me` — returns your user profile

### Infrastructure state by week
| Component | Week 1 | Week 2 | Week 3 |
|---|---|---|---|
| PostgreSQL | Auth Service | Leaderboard Service | - |
| MongoDB | - | Game Service | - |
| RabbitMQ | - | Both | - |
| SignalR | - | Game Service | - |

## Agent Working Rules
When AI agents contribute to this repo:
- Protect scope: prioritize shipping the 3-week baseline.
- Keep commits small and service-focused.
- Add tests for critical game and event flows.
- Update `docs/events.md` when event contracts change.
- Avoid introducing new infrastructure unless tied to a concrete milestone.
