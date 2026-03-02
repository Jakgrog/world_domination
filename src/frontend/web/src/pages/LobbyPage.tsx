import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import * as gameApi from '../api/game';
import { ApiError } from '../api/client';

export default function LobbyPage() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const [joinId, setJoinId] = useState('');
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  const handleCreate = async () => {
    if (!user) return;
    setError('');
    setBusy(true);
    try {
      const match = await gameApi.createMatch(user.id);
      navigate(`/game/${match.matchId}`);
    } catch (err) {
      setError(err instanceof ApiError ? err.body : 'Failed to create match.');
    } finally {
      setBusy(false);
    }
  };

  const handleJoin = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!user || !joinId.trim()) return;
    setError('');
    setBusy(true);
    try {
      await gameApi.joinMatch(joinId.trim(), user.id);
      navigate(`/game/${joinId.trim()}`);
    } catch (err) {
      setError(err instanceof ApiError ? err.body : 'Failed to join match.');
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="page lobby-page">
      <header>
        <h1>Lobby</h1>
        <span>Playing as <strong>{user?.username}</strong></span>
        <button onClick={logout}>Logout</button>
      </header>

      <section>
        <h2>Create a new match</h2>
        <button onClick={handleCreate} disabled={busy}>
          Create Match
        </button>
      </section>

      <section>
        <h2>Join an existing match</h2>
        <form onSubmit={handleJoin}>
          <input
            type="text"
            placeholder="Match ID"
            value={joinId}
            onChange={(e) => setJoinId(e.target.value)}
            required
          />
          <button type="submit" disabled={busy || !joinId.trim()}>
            Join
          </button>
        </form>
      </section>

      {error && <p className="error">{error}</p>}
    </div>
  );
}
