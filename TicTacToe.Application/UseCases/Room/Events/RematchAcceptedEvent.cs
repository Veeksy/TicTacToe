using MediatR;

namespace TicTacToe.Application.UseCases.Room.Events;

public record RematchAcceptedEvent(long RoomId) : INotification;
