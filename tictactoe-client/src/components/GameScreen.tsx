import { useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useGame } from '../hooks/useGame';
import { Board } from './Board';
import { GameOverModal } from './GameOverModal';

export function GameScreen() {
  const { roomUrl } = useParams<{ roomUrl: string }>();
  const navigate = useNavigate();
  const {
    loadRoom,
    leaveRoom,
    status,
    stats,
    mySymbol,
    isMyTurn,
    waitingForOpponent,
    error,
    setError,
  } = useGame();

  useEffect(() => {
    if (roomUrl) {
      loadRoom(roomUrl).catch(() => {
        navigate('/');
      });
    }
    console.log(stats)
  }, [roomUrl]);

  const handleLeave = async () => {
    await leaveRoom();
    navigate('/');
  };

  const handleCopyLink = () => {
    navigator.clipboard.writeText(window.location.href);
  };

  if (waitingForOpponent) {
    return (
      <div className="game-screen">
        <div className="waiting-container">
          <h2>Ожидание соперника...</h2>
          <p>Поделитесь ссылкой на комнату:</p>
          <div className="link-box">
            <code>{window.location.href}</code>
            <button onClick={handleCopyLink}>Копировать</button>
          </div>
          <button onClick={handleLeave} className="btn-leave">
            Выйти
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="game-screen">
      <div className="game-header">
        <div className="player-info">
          <span>Вы: <strong>{mySymbol}</strong></span>
        </div>
        
        {stats && (
          <div className="scoreboard">
            <p>X: {stats.player1Wins} | O: {stats.player2Wins} | Ничьи: {stats.draws}</p>
          </div>
        )}
        <div className="turn-info">
          {status === 'playing' && (
            <span>{isMyTurn ? 'Ваш ход' : 'Ход соперника'}</span>
          )}
        </div>
      </div>

      <Board />

      {status === 'finished' && <GameOverModal />}

      {error && (
        <div className="error-toast" onClick={() => setError(null)}>
          {error}
        </div>
      )}

      <button onClick={handleLeave} className="btn-leave">
        Выйти из игры
      </button>
    </div>
  );
}