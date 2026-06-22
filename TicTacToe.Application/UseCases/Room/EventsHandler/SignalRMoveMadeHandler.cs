using MediatR;
using TicTacToe.Application.Common.Interfaces;
using TicTacToe.Application.UseCases.Room.Events;

namespace TicTacToe.Application.UseCases.Room.EventsHandler;

public class SignalRMoveMadeHandler : INotificationHandler<MoveMadeEvent>
{
    private readonly IGameNotificationService _notification;

    public SignalRMoveMadeHandler(IGameNotificationService notification) => _notification = notification;

    public async Task Handle(MoveMadeEvent e, CancellationToken ct)
    {
        await _notification.SendMoveMadeAsync(e.RoomId, e.ConnectionId, e.Row, e.Col, e.Winner, ct);
    }
}
