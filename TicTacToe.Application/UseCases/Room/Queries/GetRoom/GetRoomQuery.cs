using MediatR;
using Entity = TicTacToe.Domain.Entities;

namespace TicTacToe.Application.UseCases.Room.Queries.GetRoom;

public record GetRoomQuery(string Url) : IRequest<Entity.Room>;
