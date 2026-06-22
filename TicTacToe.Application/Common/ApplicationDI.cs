using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TicTacToe.Application.Behavior;

namespace TicTacToe.Application.Common;

public static class ApplicationDI
{
    public static void AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg
            .AddBehavior(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>))
            .AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>))
            .RegisterServicesFromAssembly(assembly));
    }
}
