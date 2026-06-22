using MediatR;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Common;
using TicTacToe.Application.Common.Interfaces;
using TicTacToe.Application.Exceptions;
using TicTacToe.Application.UseCases.Room.Commands.MakeMove;
using TicTacToe.Domain;
using TicTacToe.Domain.Entities;
using TicTacToe.Domain.Enums;

public class MakeMoveCommandHandler : IRequestHandler<MakeMoveCommand>
{
    private readonly ITicTacToeDbContext _context;
    private readonly IGameNotificationService _notificationService;

    public MakeMoveCommandHandler(ITicTacToeDbContext context, IGameNotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task Handle(MakeMoveCommand request, CancellationToken ct)
    {
        var room = await _context.Rooms
            .Include(r => r.GameStat)
            .FirstOrDefaultAsync(x => x.Id == request.RoomId, ct);

        if (room is null)
            throw new NotFoundException("Комната не найдена");

        int playerNumber = room.FirstPlayerId == request.PlayerId ? 1 :
                          room.SecondPlayerId == request.PlayerId ? 2 : 0;

        if (playerNumber == 0)
            throw new BusinessException("Игрок не найден в комнате");

        if ((room.CurrentPlayerStep == PlayerStepEnum.Player1 && playerNumber != 1) ||
            (room.CurrentPlayerStep == PlayerStepEnum.Player2 && playerNumber != 2))
            throw new BusinessException("Сейчас не ваш ход");

        var position = request.Row * 3 + request.Col;

        if (!GameLogic.IsValidStep(room.GameArea, position))
            throw new BusinessException("Клетка уже занята");

        room.GameArea[position] = playerNumber;

        int? winner = GameLogic.CheckWinner(room.GameArea);

        if (winner is null)
        {
            room.CurrentPlayerStep = room.CurrentPlayerStep == PlayerStepEnum.Player1
                ? PlayerStepEnum.Player2
                : PlayerStepEnum.Player1;
        }
        else
        {
            room.CurrentPlayerStep = PlayerStepEnum.None;
        }

        await _context.SaveChangesAsync(ct);

        string? winnerConnectionId = winner switch
        {
            0 => null,
            1 => room.FirstPlayerConnectionId,
            2 => room.SecondPlayerConnectionId,
            _ => null
        };

        await _notificationService.SendMoveMadeAsync(
            room.Id,
            request.ConnectionId,
            request.Row,
            request.Col,
            winnerConnectionId,
            ct);

        if (winner is not null)
        {
            await UpdateStatistics(room, winner.Value, ct);

            await _notificationService.SendGameOverAsync(
                room.Id,
                winner,
                winner == 0,
                ct);

            await _notificationService.SendStats(room.Id, room.GameStat.Player1Win, room.GameStat.Player2Win, room.GameStat.Draw, ct);
        }
    }

    private async Task UpdateStatistics(Room room, int winner, CancellationToken ct)
    {
        var stat = room.GameStat;

        if (stat is null)
        {
            stat = new GameStat { RoomId = room.Id };
            _context.GameStats.Add(stat);
        }

        if (winner == 0)
            stat.Draw++;
        else if (winner == 1)
            stat.Player1Win++;
        else if (winner == 2)
            stat.Player2Win++;

        await _context.SaveChangesAsync(ct);
    }
}