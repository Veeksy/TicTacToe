using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Common;

public interface ITicTacToeDbContext
{
    DbSet<Room> Rooms { get; set; }
    DbSet<GameStat> GameStats { get; set; } 
    DbSet<RoomLog> RoomLogs { get; set; }

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
