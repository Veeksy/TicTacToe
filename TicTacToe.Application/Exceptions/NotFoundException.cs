using System.Net;

namespace TicTacToe.Application.Exceptions;

public class NotFoundException(string msg) : ApiException(HttpStatusCode.NotFound, msg);
