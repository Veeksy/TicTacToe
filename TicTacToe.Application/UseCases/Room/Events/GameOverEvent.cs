using MediatR;

namespace TicTacToe.Application.UseCases.Room.Events;

public record GameOverEvent(long RoomId, int? Winner, bool IsDraw) : INotification;
