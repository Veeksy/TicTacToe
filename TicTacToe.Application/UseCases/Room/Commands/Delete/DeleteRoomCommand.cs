using MediatR;

namespace TicTacToe.Application.UseCases.Room.Commands.Delete;

public record DeleteRoomCommand(long Id) : IRequest;
