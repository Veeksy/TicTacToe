using MediatR;

namespace TicTacToe.Application.UseCases.Room.Commands.MakeMove;

public record MakeMoveCommand(long RoomId, string ConnectionId, string PlayerId, int Row, int Col) : IRequest;
