import { useEffect, useState, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import * as gameApi from '../api/game';
import type { MatchState, AttackOutcome } from '../api/game';
import { ApiError } from '../api/client';
import TerritoryList from '../components/TerritoryList';
import AttackForm from '../components/AttackForm';
import AttackResult from '../components/AttackResult';

export default function GamePage() {
  const { matchId } = useParams<{ matchId: string }>();
  const { user } = useAuth();
  const navigate = useNavigate();

  const [match, setMatch] = useState<MatchState | null>(null);
  const [lastAttack, setLastAttack] = useState<AttackOutcome | null>(null);
  const [error, setError] = useState('');
  const [attacking, setAttacking] = useState(false);

  const fetchState = useCallback(async () => {
    if (!matchId) return;
    try {
      const state = await gameApi.getMatchState(matchId);
      setMatch(state);
    } catch (err) {
      if (err instanceof ApiError && err.status === 404) {
        setError('Match not found.');
      }
    }
  }, [matchId]);

  // Poll game state every 2 seconds
  useEffect(() => {
    fetchState();
    const interval = setInterval(fetchState, 2000);
    return () => clearInterval(interval);
  }, [fetchState]);

  const handleAttack = async (fromId: number, toId: number) => {
    if (!matchId || !user) return;
    setAttacking(true);
    setError('');
    try {
      const response = await gameApi.attack(matchId, user.id, fromId, toId);
      setMatch(response.match);
      setLastAttack(response.attack);
    } catch (err) {
      setError(err instanceof ApiError ? err.body : 'Attack failed.');
    } finally {
      setAttacking(false);
    }
  };

  if (!match) {
    return <div className="page">{error ? <p className="error">{error}</p> : <p>Loading...</p>}</div>;
  }

  const isMyTurn = match.currentTurnPlayerId === user?.id;
  const waitingForOpponent = match.players.length < 2;

  return (
    <div className="page game-page">
      <header>
        <h1>Match</h1>
        <span className="match-id">ID: {match.matchId}</span>
        <button onClick={() => navigate('/lobby')}>Back to Lobby</button>
      </header>

      {match.isCompleted && (
        <div className="game-over-banner">
          <h2>Game Over!</h2>
          <p>
            Winner: <strong>{match.winnerPlayerId}</strong>
            {match.winnerPlayerId === user?.id ? ' (You!)' : ''}
          </p>
        </div>
      )}

      {waitingForOpponent && !match.isCompleted && (
        <div className="waiting-banner">
          <p>Waiting for opponent to join... Share this match ID: <strong>{match.matchId}</strong></p>
        </div>
      )}

      {!waitingForOpponent && !match.isCompleted && (
        <div className="turn-indicator">
          <p>
            {isMyTurn
              ? "It's your turn! Select territories and attack."
              : `Waiting for opponent's turn...`}
          </p>
        </div>
      )}

      <section>
        <h2>Territories</h2>
        <TerritoryList territories={match.territories} currentPlayerId={user?.id ?? null} />
      </section>

      {isMyTurn && !match.isCompleted && user && (
        <section>
          <AttackForm
            territories={match.territories}
            playerId={user.id}
            onAttack={handleAttack}
            disabled={attacking}
          />
        </section>
      )}

      {lastAttack && (
        <section>
          <AttackResult result={lastAttack} />
        </section>
      )}

      {error && <p className="error">{error}</p>}
    </div>
  );
}
