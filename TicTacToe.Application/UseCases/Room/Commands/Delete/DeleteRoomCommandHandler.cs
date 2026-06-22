using MediatR;
using TicTacToe.Application.Common;
using TicTacToe.Application.Exceptions;

namespace TicTacToe.Application.UseCases.Room.Commands.Delete;

public class DeleteRoomCommandHandler : IRequestHandler<DeleteRoomCommand>
{
    private readonly ITicTacToeDbContext _context;

    public DeleteRoomCommandHandler(ITicTacToeDbContext context) => _context = context;

    public async Task Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await _context.Rooms.FindAsync([new { request.Id }], cancellationToken: cancellationToken);

        if (room is null)
            throw new NotFoundException("Комната не найдена");

        _context.Rooms.Remove(room);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
