using MediatR;
using TicTacToe.Application.Common.Interfaces;
using TicTacToe.Application.UseCases.Room.Events;

namespace TicTacToe.Application.UseCases.Room.EventsHandler;

public class SignalRGameOverHandler : INotificationHandler<GameOverEvent>
{
    private readonly IGameNotificationService _notification;

    public SignalRGameOverHandler(IGameNotificationService notification) => _notification = notification;

    public async Task Handle(GameOverEvent e, CancellationToken ct)
    {
        await _notification.SendGameOverAsync(e.RoomId, e.Winner, e.IsDraw, ct);
    }
}
