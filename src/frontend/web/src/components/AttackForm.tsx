import { useState, useMemo } from 'react';
import type { TerritoryState } from '../api/game';

interface Props {
  territories: TerritoryState[];
  playerId: string;
  onAttack: (fromId: number, toId: number) => void;
  disabled: boolean;
}

export default function AttackForm({ territories, playerId, onAttack, disabled }: Props) {
  const [fromId, setFromId] = useState<number | ''>('');
  const [toId, setToId] = useState<number | ''>('');

  const attackableTerritories = useMemo(
    () => territories.filter((t) => t.ownerPlayerId === playerId && t.units >= 2),
    [territories, playerId],
  );

  const targetTerritories = useMemo(() => {
    if (fromId === '') return [];
    const from = territories.find((t) => t.id === fromId);
    if (!from) return [];
    return territories.filter(
      (t) => from.neighborIds.includes(t.id) && t.ownerPlayerId !== playerId,
    );
  }, [territories, fromId, playerId]);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (fromId !== '' && toId !== '') {
      onAttack(fromId, toId);
    }
  };

  return (
    <form className="attack-form" onSubmit={handleSubmit}>
      <h3>Attack</h3>

      <label>
        From territory
        <select
          value={fromId}
          onChange={(e) => {
            setFromId(e.target.value ? Number(e.target.value) : '');
            setToId('');
          }}
        >
          <option value="">-- select --</option>
          {attackableTerritories.map((t) => (
            <option key={t.id} value={t.id}>
              {t.name} ({t.units} units)
            </option>
          ))}
        </select>
      </label>

      <label>
        To territory
        <select
          value={toId}
          onChange={(e) => setToId(e.target.value ? Number(e.target.value) : '')}
          disabled={fromId === ''}
        >
          <option value="">-- select --</option>
          {targetTerritories.map((t) => (
            <option key={t.id} value={t.id}>
              {t.name} ({t.units} units)
            </option>
          ))}
        </select>
      </label>

      <button type="submit" disabled={disabled || fromId === '' || toId === ''}>
        Attack!
      </button>
    </form>
  );
}
