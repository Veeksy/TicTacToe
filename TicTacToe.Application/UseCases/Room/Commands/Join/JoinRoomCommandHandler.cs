using MediatR;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Common;
using TicTacToe.Application.Common.Interfaces;
using TicTacToe.Application.Exceptions;
using TicTacToe.Application.UseCases.Room.Commands.Join;
using TicTacToe.Domain.Entities;

public class JoinRoomCommandHandler : IRequestHandler<JoinRoomCommand, Room>
{
    private readonly ITicTacToeDbContext _context;
    private readonly IGameNotificationService _notificationService;

    public JoinRoomCommandHandler(ITicTacToeDbContext context, IGameNotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<Room> Handle(JoinRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await _context.Rooms
            .Include(r => r.GameStat)
            .FirstOrDefaultAsync(x => x.URL == request.Url, cancellationToken);

        if (room is null)
            throw new NotFoundException("Комната с таким URL не найдена");

        int playerNumber = 0;

        if (room.FirstPlayerId == request.PlayerId || room.SecondPlayerId == request.PlayerId)
        {
            if (room.FirstPlayerId == request.PlayerId)
            {
                room.FirstPlayerConnectionId = request.ConnectionId;
                playerNumber = 1;
            }
            else
            {
                room.SecondPlayerConnectionId = request.ConnectionId;
                playerNumber = 2;
            }

            await _context.SaveChangesAsync(cancellationToken);

            await _notificationService.SendPlayerReconnectedAsync(
                room.Id,
                request.PlayerId,
                request.ConnectionId,
                cancellationToken);

            return room;
        }

        if (string.IsNullOrEmpty(room.FirstPlayerId))
        {
            room.FirstPlayerId = request.PlayerId;
            room.FirstPlayerConnectionId = request.ConnectionId;
            playerNumber = 1;
        }
        else if (string.IsNullOrEmpty(room.SecondPlayerId))
        {
            room.SecondPlayerId = request.PlayerId;
            room.SecondPlayerConnectionId = request.ConnectionId;
            playerNumber = 2;
        }
        else
        {
            throw new BusinessException("Комната заполнена");
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _notificationService.SendPlayerJoinedAsync(
            room.Id,
            request.ConnectionId,
            playerNumber,
            cancellationToken);

        return room;
    }
}