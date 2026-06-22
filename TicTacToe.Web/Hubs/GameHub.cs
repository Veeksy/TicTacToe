using MediatR;
using Microsoft.AspNetCore.SignalR;
using TicTacToe.Application.UseCases.Room.Commands.Join;
using TicTacToe.Application.UseCases.Room.Commands.MakeMove;
using TicTacToe.Application.UseCases.Room.Commands.Rematch;
using TicTacToe.Application.UseCases.Room.Queries.GetRoom;
using TicTacToe.Domain.Entities;

#pragma warning disable CS1591

public class GameHub : Hub
{
    private readonly IMediator _mediator;
    private static readonly Dictionary<string, string> _connectionToPlayer = new();
    private static readonly Dictionary<string, string> _playerToConnection = new();

    public GameHub(IMediator mediator) => _mediator = mediator;

    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"Игрок подключился: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"Игрок отключился: {Context.ConnectionId}");

        if (_connectionToPlayer.TryGetValue(Context.ConnectionId, out var playerId))
        {
            _connectionToPlayer.Remove(Context.ConnectionId);
            _playerToConnection.Remove(playerId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinRoomByUrl(string roomUrl, string playerId)
    {
        _connectionToPlayer[Context.ConnectionId] = playerId;
        _playerToConnection[playerId] = Context.ConnectionId;

        var room = await _mediator.Send(
            new JoinRoomCommand(roomUrl, Context.ConnectionId, playerId));

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            room.Id.ToString());
    }

    public async Task ReconnectToRoom(string roomUrl, string playerId)
    {
        _connectionToPlayer[Context.ConnectionId] = playerId;
        _playerToConnection[playerId] = Context.ConnectionId;

        var query = new GetRoomQuery(roomUrl);
        var room = await _mediator.Send(query);

        if (room != null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, room.Id.ToString());
        }
    }

    public async Task MakeMove(long roomId, int row, int col, string playerId)
    {
        var command = new MakeMoveCommand(roomId, Context.ConnectionId, playerId, row, col);
        await _mediator.Send(command);
    }

    public async Task RequestRematch(long roomId, string playerId)
    {
        var command = new RematchCommand(roomId, playerId, false);
        await _mediator.Send(command);
    }

    public async Task AcceptRematch(long roomId, string playerId)
    {
        var command = new RematchCommand(roomId, playerId, true);
        await _mediator.Send(command);
    }

    public async Task LeaveRoom(string roomUrl, string playerId)
    {
        var room = await _mediator.Send(new GetRoomQuery(roomUrl));
        if (room != null)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, room.Id.ToString());
        }

        _connectionToPlayer.Remove(Context.ConnectionId);
        _playerToConnection.Remove(playerId);
    }
}