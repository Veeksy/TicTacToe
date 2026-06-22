namespace TicTacToe.Domain;

public static class GameLogic
{
    private static readonly int[][] WinLines =
    [
        [0, 1, 2],
        [3, 4, 5],
        [6, 7, 8],
        [0, 3, 6],
        [1, 4, 7],
        [2, 5, 8],
        [0, 4, 8],
        [2, 4, 6]
    ];

    public static int? CheckWinner(int[] board)
    {
        foreach (var line in WinLines)
        {
            int cell = board[line[0]];
            if (cell == 0) continue;
            if (board[line[1]] == cell && board[line[2]] == cell)
                return cell;
        }

        if (board.All(x => x != 0))
            return 0;

        return null;
    }

    public static bool IsValidStep(int[] board, int position) 
    {
        if (position < 0 || position >= board.Length) return false;

        return board[position] == 0;
    }

}
