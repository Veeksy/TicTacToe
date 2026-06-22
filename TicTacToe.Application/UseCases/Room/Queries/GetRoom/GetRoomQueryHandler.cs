using MediatR;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Common;
using TicTacToe.Application.Exceptions;
using Entity = TicTacToe.Domain.Entities;

namespace TicTacToe.Application.UseCases.Room.Queries.GetRoom;

public class GetRoomQueryHandler : IRequestHandler<GetRoomQuery, Entity.Room>
{
    private readonly ITicTacToeDbContext _context;

    public GetRoomQueryHandler(ITicTacToeDbContext context)
    {
        _context = context;
    }

    public async Task<Entity.Room> Handle(GetRoomQuery request, CancellationToken cancellationToken)
    {
        var room = await _context.Rooms.AsNoTracking()
            .FirstOrDefaultAsync(x => x.URL == request.Url);

        if (room is null)
            throw new NotFoundException($"Комната с Url: {request.Url} не найдена");

        return room;
    }
}
