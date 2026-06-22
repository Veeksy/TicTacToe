namespace TicTacToe.Application.Common.Interfaces;

public interface IGameNotificationService
{
    Task SendGameOverAsync(long roomId, int? winner, bool isDraw, CancellationToken ct);
    Task SendStats(long roomId, int player1Wins, int player2Wins, int draws, CancellationToken ct);
    Task SendMoveMadeAsync(long roomId, string connectionId, int row, int col, string? winnerConnectionId, CancellationToken ct);
    Task SendPlayerJoinedAsync(long roomId, string joinerConnectionId, int playerNumber, CancellationToken ct);
    Task SendRematchRequestedAsync(long roomId, string playerId, CancellationToken ct);
    Task SendRematchAcceptedAsync(long roomId, CancellationToken ct);
    Task SendPlayerReconnectedAsync(long roomId, string playerId, string connectionId, CancellationToken ct);
}