using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Infrastructure.Configurations;

public class RoomLogConfiguration : IEntityTypeConfiguration<RoomLog>
{
    public void Configure(EntityTypeBuilder<RoomLog> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Comment)
            .HasMaxLength(1000);

        builder.HasOne(x => x.Room)
            .WithMany(x => x.RoomLogs)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
