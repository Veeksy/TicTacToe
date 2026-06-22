using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Reflection;
using TicTacToe.Application.Common;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Infrastructure;

public class TicTacToeDbContext(DbContextOptions<TicTacToeDbContext> options) : DbContext(options), ITicTacToeDbContext
{
    public DbSet<Room> Rooms { get; set; }
    public DbSet<GameStat> GameStats { get; set; }
    public DbSet<RoomLog> RoomLogs { get; set; }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        return await Database.BeginTransactionAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder optionsBuilder)
    {
        optionsBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
