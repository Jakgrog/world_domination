import { apiFetch } from './client';

export interface TerritoryState {
  id: number;
  name: string;
  ownerPlayerId: string | null;
  units: number;
  neighborIds: number[];
}

export interface MatchState {
  matchId: string;
  players: string[];
  currentTurnPlayerId: string | null;
  isCompleted: boolean;
  winnerPlayerId: string | null;
  createdAtUtc: string;
  lastIncomeTickAtUtc: string;
  incomeTickInterval: string;
  territories: TerritoryState[];
}

export interface AttackResolution {
  attackerRolls: number[];
  defenderRolls: number[];
  attackerLosses: number;
  defenderLosses: number;
}

export interface AttackOutcome {
  fromTerritoryId: number;
  toTerritoryId: number;
  resolution: AttackResolution;
  territoryConquered: boolean;
  matchCompleted: boolean;
  winnerPlayerId: string | null;
}

export interface AttackResponse {
  attack: AttackOutcome;
  match: MatchState;
}

export function createMatch(hostPlayerId: string): Promise<MatchState> {
  return apiFetch<MatchState>('/api/game/matches', {
    method: 'POST',
    body: JSON.stringify({ hostPlayerId }),
  });
}

export function joinMatch(matchId: string, playerId: string): Promise<MatchState> {
  return apiFetch<MatchState>(`/api/game/matches/${matchId}/join`, {
    method: 'POST',
    body: JSON.stringify({ playerId }),
  });
}

export function getMatchState(matchId: string): Promise<MatchState> {
  return apiFetch<MatchState>(`/api/game/matches/${matchId}/state`);
}

export function attack(
  matchId: string,
  playerId: string,
  fromTerritoryId: number,
  toTerritoryId: number,
): Promise<AttackResponse> {
  return apiFetch<AttackResponse>(`/api/game/matches/${matchId}/attack`, {
    method: 'POST',
    body: JSON.stringify({ playerId, fromTerritoryId, toTerritoryId }),
  });
}
