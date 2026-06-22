using MediatR;
using Entity = TicTacToe.Domain.Entities;

namespace TicTacToe.Application.UseCases.Room.Commands.Create;

public record CreateRoomCommand(string ConnectionId, string PlayerId) : IRequest<Entity.Room>;