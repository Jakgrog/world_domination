# Scaffold Log

This file explains what was scaffolded and why, so you can review and learn the structure.

## Top-Level
- `AGENTS.md`
  - Project-level agent instructions and scope guardrails.
- `Game.sln`
  - .NET solution file that groups all projects.
- `global.json`
  - Pins SDK version to `8.0.418` for consistent builds.
- `README.md`
  - Quick start commands and folder overview.
- `.gitignore`
  - Prevents committing `bin/`, `obj/`, local SDK folder, and editor noise.
- `.dockerignore`
  - Keeps Docker build context smaller by excluding build outputs and local tooling folders.
- `scripts/use-dotnet.sh`
  - Helper script that sets `DOTNET_ROOT` and `PATH` to use the local `.dotnet` install.

## Source Code (`src/`)
- `src/services/GameService/GameService.Api/`
  - Web API entrypoint for the territory gameplay service.
  - Key files:
    - `Program.cs`
      - Minimal endpoints: create match, join, attack, get state, health.
      - Wires DI for in-memory match store and dice roller.
    - `Configuration/GameOptions.cs`
      - Config section for game options (`IncomeTickSeconds`).
    - `Models/MatchRequests.cs`
      - Request DTOs for create/join/attack endpoints.
    - `Stores/IMatchStore.cs`
      - Abstraction for match storage.
    - `Stores/InMemoryMatchStore.cs`
      - In-memory match persistence for early development.
    - `appsettings.json` + `appsettings.Development.json`
      - Includes `Game:IncomeTickSeconds` (default `60` for local testing).
    - `GameService.Api.http`
      - Sample HTTP requests for quick manual endpoint testing.
    - `GameService.Api.csproj`
      - API project config and references to Domain + Shared.Contracts.
    - `Dockerfile`
      - Multi-stage image build for containerized local/cloud runs.

- `src/services/GameService/GameService.Domain/`
  - Pure gameplay/domain logic (no web/database dependencies).
  - Key files:
    - `Match.cs`
      - Core aggregate with players, territories, turns, income ticks, attack execution, and win condition.
    - `Territory.cs`
      - Territory state + domain methods for ownership and units.
    - `AttackResolver.cs`
      - Dice-comparison combat logic.
    - `AttackResolution.cs`
      - Dice rolls and casualty result shape.
    - `AttackOutcome.cs`
      - Attack result including conquest/completion flags.
    - `MapDefinition.cs`
      - Initial 12-territory map and adjacency.
    - `MatchState.cs`
      - Snapshot records returned to API/clients.
    - `IDiceRoller.cs` + `RandomDiceRoller.cs`
      - Abstraction for testable randomness.
    - `GameRuleViolationException.cs`
      - Domain-friendly exception for invalid game actions.
    - `GameService.Domain.csproj`
      - Domain project configuration.

- `src/services/AuthService/AuthService.Api/`
  - Starter Auth microservice shell.
  - Key files:
    - `Program.cs`
      - Root endpoint + health + Swagger (no auth logic yet).
    - `AuthService.Api.http`
      - Quick local endpoint calls.
    - `AuthService.Api.csproj`
      - Project config and reference to Shared.Contracts.
    - `Dockerfile`
      - Multi-stage image build.

- `src/services/LeaderboardService/LeaderboardService.Api/`
  - Starter Leaderboard microservice shell.
  - Key files:
    - `Program.cs`
      - Root endpoint + health + Swagger (consumer/storage logic to be added).
    - `LeaderboardService.Api.http`
      - Quick local endpoint calls.
    - `LeaderboardService.Api.csproj`
      - Project config and reference to Shared.Contracts.
    - `Dockerfile`
      - Multi-stage image build.

- `src/shared/Shared.Contracts/`
  - Shared message contract project for cross-service events.
  - Key files:
    - `Events/GameFinishedEvent.cs`
      - Event contract intended for broker integration later.
    - `Shared.Contracts.csproj`
      - Class library configuration.

- `src/frontend/web/`
  - Placeholder for future React frontend.
  - Key files:
    - `README.md`
      - Defines minimal frontend scope for this phase.

## Tests (`tests/`)
- `tests/GameService.Domain.Tests/`
  - Unit tests for domain logic.
  - Key files:
    - `AttackResolverTests.cs`
      - Verifies dice combat behavior.
    - `MatchTests.cs`
      - Verifies setup, conquest, win condition, and income tick behavior.
    - `FixedDiceRoller.cs`
      - Deterministic roller used to make tests stable.
    - `GameService.Domain.Tests.csproj`
      - xUnit test project configuration + project reference to Domain.

## Infrastructure (`infra/`)
- `infra/docker-compose.yml`
  - Starter compose file for the three API services using the included Dockerfiles.
  - DB/broker intentionally deferred to keep early scope focused.

## Documentation (`docs/`)
- `docs/game-rules.md`
  - First version of gameplay rules (territories, dice, income, win condition).
- `docs/scaffold-log.md` (this file)
  - Explains scaffold output and intent.

## Generated but Not Important to Learn
- `bin/` and `obj/` folders (build artifacts)
- `Properties/launchSettings.json` in API projects (local run profiles from template)

You can ignore those while learning core architecture and domain modeling.
