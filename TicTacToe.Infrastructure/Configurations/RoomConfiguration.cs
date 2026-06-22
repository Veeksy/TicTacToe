using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Infrastructure.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.URL)
            .HasMaxLength(15);

        builder.HasMany(x=>x.RoomLogs)
            .WithOne(x=>x.Room)
            .HasForeignKey(x=>x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.GameStat)
            .WithOne(x => x.Room)
            .HasForeignKey<GameStat>(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.URL).IsUnique();
    }
}
