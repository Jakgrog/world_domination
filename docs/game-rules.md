# Game Rules (Initial Learning Scope)

This document defines the first implementation target for the territory conquest game.

## Match Setup
- 2 players per match.
- Map has 12 fixed territories with predefined adjacency.
- When player 2 joins, territories are assigned alternately.
- Each territory starts with 3 units.

## Turn Flow
- The game is turn-based.
- Current player chooses:
  - `fromTerritoryId` they own
  - `toTerritoryId` owned by opponent and adjacent to origin
- Origin territory must have at least 2 units to attack.

## Dice Combat (Risk-like)
- Attacker rolls `min(3, attackerUnits - 1)` dice.
- Defender rolls `min(2, defenderUnits)` dice.
- Dice are sorted descending for both sides.
- Compare highest-to-highest for each pair:
  - Attacker die > Defender die: defender loses 1 unit.
  - Otherwise: attacker loses 1 unit (defender wins ties).

## Conquest
- If defender reaches 0 units, territory is conquered.
- Attacker moves units into conquered territory (current implementation moves up to 3 while leaving 1 behind).

## Income
- Players gain reinforcement units every income tick.
- Production target: hourly tick.
- Local/dev target: configurable tick (default 60 seconds) for fast testing.
- Current simple formula:
  - Reinforcement per player per tick = `max(1, ownedTerritories / 3)`.

## Win Condition
- A player wins when all territories are owned by that player.

## Deliberately Deferred
- Alliances/cards/continents.
- More than 2 players.
- Complex balancing.
- Fog of war/anti-cheat.
