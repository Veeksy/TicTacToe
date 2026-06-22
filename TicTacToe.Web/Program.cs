using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using TicTacToe.Application.Common;
using TicTacToe.Application.Common.Interfaces;
using TicTacToe.Infrastructure;
using TicTacToe.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(
            "http://localhost:3000",
            "http://localhost:5173",
            "https://localhost:3000",  // Добавь HTTPS версии
            "https://localhost:5173"   // Добавь HTTPS версии
        )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IGameNotificationService, GameNotificationService>();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Order API", Version = "v1" });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

builder.Services.AddSignalR();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TicTacToeDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    var retryCount = 0;
    const int maxRetries = 10;

    while (retryCount < maxRetries)
    {
        try
        {
            logger.LogInformation("Applying migrations...");

            await dbContext.Database.MigrateAsync();

            logger.LogInformation("Database schema is ready");
            break;
        }
        catch (Exception ex)
        {
            retryCount++;

            if (retryCount == maxRetries)
            {
                logger.LogError(ex, "Failed to apply migrations");
                throw;
            }

            logger.LogWarning(ex, "Database not ready. Retrying in 5 seconds...");
            await Task.Delay(5000);
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseCors();

app.UseRouting();

app.MapHub<GameHub>("hub");

app.UseAuthorization();

app.MapControllers();

app.Run();
