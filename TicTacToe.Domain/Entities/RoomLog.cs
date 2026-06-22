using TicTacToe.Domain.Common;

namespace TicTacToe.Domain.Entities;

/// <summary>
/// Логи комнаты, для красоты и статистики
/// </summary>
public class RoomLog : BaseEntity
{
    /// <summary>
    /// Привязка по Id
    /// </summary>
    public long RoomId { get; set; }

    /// <summary>
    /// Комментарий
    /// </summary>
    public required string Comment { get; set; }

    /// <summary>
    /// Навигационное свойство
    /// </summary>
    public Room Room { get; set; } = default!;
}
