using MediatR;
using Entity = TicTacToe.Domain.Entities;

namespace TicTacToe.Application.UseCases.Room.Commands.Join;

public record JoinRoomCommand(string Url, string ConnectionId, string PlayerId) : IRequest<Entity.Room>;
