using MediatR;
using TicTacToe.Application.Common;
using TicTacToe.Application.UseCases.Room.Events;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.UseCases.Room.EventsHandler;

public class LogGameOverHandler : INotificationHandler<GameOverEvent>
{
    private readonly ITicTacToeDbContext _context;

    public LogGameOverHandler(ITicTacToeDbContext context) => _context = context;

    public async Task Handle(GameOverEvent e, CancellationToken ct)
    {
        var comment = e.IsDraw
            ? "Ничья"
            : $"Игрок {e.Winner} победил";

        _context.RoomLogs.Add(new RoomLog
        {
            RoomId = e.RoomId,
            Comment = comment
        });
        await _context.SaveChangesAsync(ct);
    }
}
