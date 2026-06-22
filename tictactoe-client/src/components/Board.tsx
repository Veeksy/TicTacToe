import { useGame } from '../hooks/useGame';

export function Board() {
  const { board, isMyTurn, status, MakeMove, lastMove } = useGame();

  function handleClick(row: number, col: number) {
    if (!isMyTurn || status !== 'playing' || board[row][col]) return;
    MakeMove(row, col);
  }

  return (
    <div className="board">
      {board.map((row, r) =>
        row.map((cell, c) => {
          const isLastMove = lastMove?.row === r && lastMove?.col === c;
          return (
            <button
              key={`${r}-${c}`}
              className={`cell ${cell === 'X' ? 'cell-x' : ''} ${cell === 'O' ? 'cell-o' : ''} ${isLastMove ? 'cell-last' : ''}`}
              onClick={() => handleClick(r, c)}
              disabled={!!cell || !isMyTurn || status !== 'playing'}
            >
              {cell}
            </button>
          );
        })
      )}
    </div>
  );
}