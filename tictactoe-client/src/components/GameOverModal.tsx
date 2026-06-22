import { useGame } from '../hooks/useGame';

export function GameOverModal() {
    const { winner, mySymbol, stats, rematchRequested, requestRematch, acceptRematch } = useGame();

    const message =
        winner === 'draw'
            ? 'Ничья!'
            : winner === mySymbol
                ? 'Вы победили!'
                : 'Вы проиграли!';

    return (
        <div className="game-over-overlay">
            <div className="game-over-modal">
                <h2>{message}</h2>

                {winner !== 'draw' && <p>Победитель: {winner}</p>}

                {stats && (
                    <div className="scoreboard">
                        <p>X: {stats.player1Wins} | O: {stats.player2Wins} | Ничьи: {stats.draws}</p>
                    </div>
                )}

                <div className="game-over-actions">
                    {!rematchRequested ? (
                        <button onClick={requestRematch}>Предложить реванш</button>
                    ) : (
                        <button onClick={acceptRematch}>Принять реванш</button>
                    )}
                </div>
            </div>
        </div>
    );
}