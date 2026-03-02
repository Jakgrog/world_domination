import type { AttackOutcome } from '../api/game';

interface Props {
  result: AttackOutcome;
}

export default function AttackResult({ result }: Props) {
  const { resolution, territoryConquered, matchCompleted, winnerPlayerId } = result;

  return (
    <div className="attack-result">
      <h3>Attack Result</h3>
      <p>
        <strong>Attacker rolled:</strong> [{resolution.attackerRolls.join(', ')}]
        &nbsp;&mdash;&nbsp;
        <strong>Defender rolled:</strong> [{resolution.defenderRolls.join(', ')}]
      </p>
      <p>
        Attacker lost <strong>{resolution.attackerLosses}</strong> unit(s),
        Defender lost <strong>{resolution.defenderLosses}</strong> unit(s).
      </p>
      {territoryConquered && <p className="conquered">Territory conquered!</p>}
      {matchCompleted && (
        <p className="match-over">Game over — winner: <strong>{winnerPlayerId}</strong></p>
      )}
    </div>
  );
}
