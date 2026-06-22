using Microsoft.AspNetCore.SignalR;
using System.Reflection;
using TicTacToe.Application.Common.Interfaces;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Web.Services;

#pragma warning disable CS1591 // Отсутствует комментарий XML для открытого видимого типа или члена
public class GameNotificationService : IGameNotificationService
{
    private readonly IHubContext<GameHub> _hub;

    public GameNotificationService(IHubContext<GameHub> hub) => _hub = hub;

    public async Task SendGameOverAsync(long roomId, int? winner, bool isDraw, CancellationToken ct)
    {
        await _hub.Clients.Group(roomId.ToString())
            .SendAsync("GameOver", new { Winner = winner, IsDraw = isDraw, RoomId = roomId }, ct);
    }

    public async Task SendStats(long roomId, int player1Wins, int player2Wins, int draws, CancellationToken ct)
    {
        await _hub.Clients.Group(roomId.ToString())
            .SendAsync("GameStats", new { Player1Wins = player1Wins, Player2Wins = player2Wins, Draws = draws }, ct);
    }

    public async Task SendMoveMadeAsync(long roomId, string connectionId, int row, int col, string? winnerConnectionId, CancellationToken ct)
    {
        await _hub.Clients.Group(roomId.ToString())
            .SendAsync("MoveMade", new
            {
                RoomId = roomId,
                ConnectionId = connectionId,
                Row = row,
                Col = col,
                WinnerConnectionId = winnerConnectionId
            }, ct);
    }

    public async Task SendPlayerJoinedAsync(long roomId, string joinerConnectionId, int playerNumber, CancellationToken ct)
    {
        await _hub.Clients.Group(roomId.ToString())
            .SendAsync("PlayerJoined", new
            {
                RoomId = roomId,
                ConnectionId = joinerConnectionId,
                PlayerNumber = playerNumber
            }, ct);
    }

    public async Task SendRematchRequestedAsync(long roomId, string playerId, CancellationToken ct)
    {
        await _hub.Clients.Group(roomId.ToString())
            .SendAsync("RematchRequested", new
            {
                RoomId = roomId,
                PlayerId = playerId
            }, ct);
    }

    public async Task SendRematchAcceptedAsync(long roomId, CancellationToken ct)
    {
        await _hub.Clients.Group(roomId.ToString())
            .SendAsync("RematchAccepted", new
            {
                RoomId = roomId
            }, ct);
    }

    public async Task SendPlayerReconnectedAsync(long roomId, string playerId, string connectionId, CancellationToken ct)
    {
        await _hub.Clients.Group(roomId.ToString())
            .SendAsync("PlayerReconnected", new
            {
                RoomId = roomId,
                PlayerId = playerId,
                ConnectionId = connectionId
            }, ct);
    }
  
}