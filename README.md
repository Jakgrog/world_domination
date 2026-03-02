# Game Learning Project

Backend-focused, Risk-style territory conquest game scaffolded for a 3-week learning plan.

## Prerequisites
- Local .NET SDK in this repo (`.dotnet`) via `scripts/use-dotnet.sh`

## Quick Start
```bash
cd /mnt/d/projects/Game
source scripts/use-dotnet.sh
dotnet build Game.sln
dotnet test Game.sln
```

Run a service:
```bash
source scripts/use-dotnet.sh
dotnet run --project src/services/GameService/GameService.Api
```

Container startup:
```bash
docker compose -f infra/docker-compose.yml up --build
```

## Project Structure
- `src/services/*` microservice APIs + domain logic
- `src/shared/Shared.Contracts` shared event/message contracts
- `tests/*` unit tests
- `infra/docker-compose.yml` container orchestration starter
- `docs/game-rules.md` initial gameplay rules
- `docs/scaffold-log.md` explanation of scaffolded files/folders
