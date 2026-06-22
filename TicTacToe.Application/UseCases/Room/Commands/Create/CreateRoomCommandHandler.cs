using MediatR;
using System.Security.Cryptography;
using TicTacToe.Application.Common;
using TicTacToe.Domain.Enums;
using Entity = TicTacToe.Domain.Entities;

namespace TicTacToe.Application.UseCases.Room.Commands.Create;

public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, Entity.Room>
{
    private readonly ITicTacToeDbContext _context;

    public CreateRoomCommandHandler(ITicTacToeDbContext context) => _context = context;

    public async Task<Entity.Room> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var newRoom = new Entity.Room
        {
            URL = CreateLink(),
            FirstPlayerId = request.PlayerId,
            FirstPlayerConnectionId = request.ConnectionId,
            CurrentPlayerStep = PlayerStepEnum.Player1,
            GameArea = new int[9]
        };

        _context.Rooms.Add(newRoom);
        await _context.SaveChangesAsync(cancellationToken);

        return newRoom;
    }

    private string CreateLink()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(8);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}