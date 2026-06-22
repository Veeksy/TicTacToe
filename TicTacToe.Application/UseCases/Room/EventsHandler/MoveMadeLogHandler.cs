using MediatR;
using TicTacToe.Application.Common;
using TicTacToe.Application.UseCases.Room.Events;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.UseCases.Room.EventsHandler;

public class MoveMadeLogHandler : INotificationHandler<MoveMadeEvent>
{
    private readonly ITicTacToeDbContext _context;

    public MoveMadeLogHandler(ITicTacToeDbContext context) => _context = context;

    public async Task Handle(MoveMadeEvent e, CancellationToken ct)
    {

        _context.RoomLogs.Add(new RoomLog
        {
            RoomId = e.RoomId,
            Comment = $"Игрок {e.ConnectionId} сделал ход {e.Row}x{e.Col}"
        });
        await _context.SaveChangesAsync(ct);
    }
}
