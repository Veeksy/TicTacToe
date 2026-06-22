using TicTacToe.Domain.Common;
using TicTacToe.Domain.Enums;

namespace TicTacToe.Domain.Entities;

/// <summary>
/// Сущность комнат
/// </summary>
public class Room : BaseEntity
{
    /// <summary>
    /// Ссылка на комнату
    /// </summary>
    public string URL { get; set; }

    /// <summary>
    /// Чей ход
    /// </summary>
    public PlayerStepEnum CurrentPlayerStep { get; set; }

    /// <summary>
    /// Постоянный ID первого игрока
    /// </summary>
    public string? FirstPlayerId { get; set; }

    /// <summary>
    /// Постоянный ID второго игрока
    /// </summary>
    public string? SecondPlayerId { get; set; }

    /// <summary>
    /// ConnectionId первого игрока
    /// </summary>
    public string FirstPlayerConnectionId { get; set; } = string.Empty;

    /// <summary>
    /// ConnectionId второго игрока
    /// </summary>
    public string SecondPlayerConnectionId { get; set; } = string.Empty;

    /// <summary>
    /// Игровое поле
    /// </summary>
    public int[] GameArea { get; set; } = new int[9];

    /// <summary>
    /// Навигационное свойство
    /// </summary>
    public ICollection<RoomLog> RoomLogs { get; set; } = new List<RoomLog>();

    /// <summary>
    /// Навигационное свойство
    /// </summary>
    public GameStat GameStat { get; set; }
}
