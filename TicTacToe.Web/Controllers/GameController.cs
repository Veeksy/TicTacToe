using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Application.UseCases.Room.Commands.Create;
using TicTacToe.Application.UseCases.Room.Commands.Join;
using TicTacToe.Application.UseCases.Room.Commands.MakeMove;
using TicTacToe.Application.UseCases.Room.Queries.GetRoom;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Web.Controllers;

/// <summary>
/// Игровой контроллер
/// </summary>
/// <param name="sender"></param>
[Route("api/[controller]")]
[ApiController]
public class GameController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Получить комнату
    /// </summary>
    /// <param name="URL"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpGet("rooms/{URL}")]
    [ProducesResponseType(typeof(Room), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Room>> Get(string URL, CancellationToken token)
    {
        var room = await sender.Send(new GetRoomQuery(URL), token);

        return Ok(room);
    }


    /// <summary>
    /// Создать комнату
    /// </summary>
    /// <param name="command"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpPost("Create")]
    [ProducesResponseType(typeof(RedirectHttpResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<Created<Room>> Create([FromBody] CreateRoomCommand command, CancellationToken token)
    {
        var room = await sender.Send(command, token);

        return TypedResults.Created($"/{nameof(Room)}/{room.URL}", room);
    }

    /// <summary>
    /// Присоединиться в комнату
    /// </summary>
    /// <param name="command"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpPost("Join")]
    [ProducesResponseType(typeof(Room), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<Ok<Room>> Join([FromBody] JoinRoomCommand command, CancellationToken token)
    {
        var room = await sender.Send(command, token);

        return TypedResults.Ok(room);
    }

    /// <summary>
    /// Сделать ход
    /// </summary>
    /// <param name="command"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpPost("MakeMove")]
    [ProducesResponseType(typeof(Room), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<Ok> MoveMade([FromBody] MakeMoveCommand command, CancellationToken token)
    {
        await sender.Send(command, token);

        return TypedResults.Ok();
    }
}
