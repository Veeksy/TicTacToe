# TicTacToe.Web/Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY TicTacToe.Web/TicTacToe.Web.csproj TicTacToe.Web/
COPY TicTacToe.Application/TicTacToe.Application.csproj TicTacToe.Application/
COPY TicTacToe.Domain/TicTacToe.Domain.csproj TicTacToe.Domain/
COPY TicTacToe.Infrastructure/TicTacToe.Infrastructure.csproj TicTacToe.Infrastructure/

RUN dotnet restore TicTacToe.Web/TicTacToe.Web.csproj

COPY TicTacToe.Web/ TicTacToe.Web/
COPY TicTacToe.Application/ TicTacToe.Application/
COPY TicTacToe.Domain/ TicTacToe.Domain/
COPY TicTacToe.Infrastructure/ TicTacToe.Infrastructure/

RUN dotnet publish TicTacToe.Web/TicTacToe.Web.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "TicTacToe.Web.dll"]