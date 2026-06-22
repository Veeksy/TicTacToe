using System.Net;
using TicTacToe.Application.Exceptions;

public class BusinessException : ApiException
{
    public string ErrorCode { get; }

    public BusinessException(string message, string errorCode = null, HttpStatusCode status = HttpStatusCode.BadRequest)
        : base(status, message)
    {
        ErrorCode = errorCode;
    }
}