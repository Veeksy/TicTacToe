using MediatR;

namespace TicTacToe.Application.UseCases.Room.Events;

public record RematchRequestedEvent(long RoomId, string PlayerId) : INotification;
