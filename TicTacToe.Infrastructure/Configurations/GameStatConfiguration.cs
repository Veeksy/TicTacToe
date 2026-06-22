using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Infrastructure.Configurations;

public class GameStatConfiguration : IEntityTypeConfiguration<GameStat>
{
    public void Configure(EntityTypeBuilder<GameStat> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Room)
            .WithOne(x => x.GameStat)
            .HasForeignKey<GameStat>(x => x.RoomId);
    }
}
