using MediatR;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Common;
using TicTacToe.Application.Common.Interfaces;
using TicTacToe.Application.Exceptions;
using TicTacToe.Application.UseCases.Room.Commands.Rematch;
using TicTacToe.Domain.Enums;

public class RematchCommandHandler : IRequestHandler<RematchCommand>
{
    private readonly ITicTacToeDbContext _context;
    private readonly IGameNotificationService _notificationService;

    public RematchCommandHandler(ITicTacToeDbContext context, IGameNotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task Handle(RematchCommand request, CancellationToken ct)
    {
        var room = await _context.Rooms
            .Include(r => r.GameStat)
            .FirstOrDefaultAsync(x => x.Id == request.RoomId, ct);

        if (room is null)
            throw new NotFoundException("Комната не найдена");

        if (!request.Accept)
        {
            await _notificationService.SendRematchRequestedAsync(room.Id, request.PlayerId, ct);
        }
        else
        {
            room.GameArea = new int[9];
            room.CurrentPlayerStep = PlayerStepEnum.Player1;

            await _context.SaveChangesAsync(ct);

            await _notificationService.SendRematchAcceptedAsync(room.Id, ct);
        }
    }
}