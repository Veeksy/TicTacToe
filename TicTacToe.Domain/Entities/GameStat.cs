using TicTacToe.Domain.Common;

namespace TicTacToe.Domain.Entities;

/// <summary>
/// Статистика по игре
/// </summary>
public class GameStat : BaseEntity
{
    /// <summary>
    /// Ид комнаты
    /// </summary>
    public long RoomId {  get; set; }

    /// <summary>
    /// Побед игрока 1
    /// </summary>
    public int Player1Win { get; set; }

    /// <summary>
    /// Побед игрока 2
    /// </summary>
    public int Player2Win { get; set; }

    /// <summary>
    /// Кол-во ничья
    /// </summary>
    public int Draw { get; set; }

    /// <summary>
    /// Навигационное свойство
    /// </summary>
    public Room Room { get; set; }
}
