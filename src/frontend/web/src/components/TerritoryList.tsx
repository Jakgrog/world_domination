import type { TerritoryState } from '../api/game';

interface Props {
  territories: TerritoryState[];
  currentPlayerId: string | null;
}

export default function TerritoryList({ territories, currentPlayerId }: Props) {
  return (
    <table className="territory-table">
      <thead>
        <tr>
          <th>ID</th>
          <th>Name</th>
          <th>Owner</th>
          <th>Units</th>
          <th>Neighbors</th>
        </tr>
      </thead>
      <tbody>
        {territories.map((t) => (
          <tr
            key={t.id}
            className={t.ownerPlayerId === currentPlayerId ? 'own-territory' : 'enemy-territory'}
          >
            <td>{t.id}</td>
            <td>{t.name}</td>
            <td>{t.ownerPlayerId ?? '—'}</td>
            <td>{t.units}</td>
            <td>{t.neighborIds.join(', ')}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
