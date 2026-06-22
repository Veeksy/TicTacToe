using MediatR;

namespace TicTacToe.Application.UseCases.Room.Events;

public record MoveMadeEvent(long RoomId, string ConnectionId, int Row, int Col, string? Winner) : INotification;
