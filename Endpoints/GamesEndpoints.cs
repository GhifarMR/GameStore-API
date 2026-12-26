using System;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";

    private static readonly List<GameDto> games = [
        new GameDto(1, "Minecraft", "Sandbox", 29.99m, new DateOnly(2011, 11, 18)),
        new GameDto(2, "Grand Theft Auto VI", "Action-Adventure", 79.99m, new DateOnly(2026, 11, 19)),
        new GameDto(3, "Call of Duty: Warzone", "Battle Royale", 0m, new DateOnly(2020, 3, 10)),
        new GameDto(4, "Elden Ring", "Action RPG", 59.99m, new DateOnly(2022, 2, 25)),
        new GameDto(5, "The Witcher 3: Wild Hunt", "Action RPG", 39.99m, new DateOnly(2015, 5, 19)),
        new GameDto(6, "Red Dead Redemption 2", "Action-Adventure", 59.99m, new DateOnly(2018, 10, 26)),
        new GameDto(7, "Cyberpunk 2077", "Action RPG", 59.99m, new DateOnly(2020, 12, 10)),
        new GameDto(8, "Baldur's Gate 3", "RPG", 59.99m, new DateOnly(2023, 8, 3)),
        new GameDto(9, "Valorant", "Tactical Shooter", 0m, new DateOnly(2020, 6, 2)),
        new GameDto(10, "Counter-Strike 2", "FPS", 0m, new DateOnly(2023, 9, 27)),
        new GameDto(11, "Stardew Valley", "Simulation", 14.99m, new DateOnly(2016, 2, 26)),
        new GameDto(12, "Terraria", "Sandbox", 9.99m, new DateOnly(2011, 5, 16)),
        new GameDto(13, "The Legend of Zelda: Tears of the Kingdom", "Action-Adventure", 69.99m, new DateOnly(2023, 5, 12)),
        new GameDto(14, "God of War Ragnarök", "Action-Adventure", 69.99m, new DateOnly(2022, 11, 9)),
        new GameDto(15, "Hollow Knight", "Metroidvania", 14.99m, new DateOnly(2017, 2, 24)),
        new GameDto(16, "Hades", "Roguelike", 24.99m, new DateOnly(2020, 9, 17)),
        new GameDto(17, "Street Fighter 6", "Fighting", 59.99m, new DateOnly(2023, 6, 2)),
        new GameDto(18, "EA Sports FC 25", "Sports", 69.99m, new DateOnly(2024, 9, 27)),
        new GameDto(19, "Forza Horizon 5", "Racing", 59.99m, new DateOnly(2021, 11, 9)),
        new GameDto(20, "Genshin Impact", "Action RPG", 0m, new DateOnly(2020, 9, 28)),
    ];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        //? GET /games
        group.MapGet("/", () => games);

        //? GET /games/{id}
        group.MapGet("/{id}", (int id) =>
        {
            var game = games.Find(game => game.Id == id);

            return game is null ? Results.NotFound() : Results.Ok(game);
        })
        .WithName(GetGameEndpointName);

        //? POST /games
        group.MapPost("/", (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            Game game = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(game);
            dbContext.SaveChanges();

            GameDetailsDto gameDto = new(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = gameDto.Id }, gameDto);

        });

        //? PUT games/{id} 
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });

        //? DELETE /games/{id}
        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(game => game.Id == id);

            return Results.NoContent();
        });

    }
}
