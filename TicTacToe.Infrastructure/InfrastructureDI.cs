using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicTacToe.Application.Common;

namespace TicTacToe.Infrastructure;

public static class InfrastructureDI 
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ITicTacToeDbContext, TicTacToeDbContext>(config => 
        config.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
    }
}
