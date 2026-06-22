using MediatR;

namespace TicTacToe.Application.UseCases.Room.Commands.Rematch;

public record RematchCommand(long RoomId, string PlayerId, bool Accept) : IRequest;
