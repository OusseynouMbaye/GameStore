using GameStore.Api.Dtos;
using GameStore.Api.Models;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{

    const string GetGameEndpointName = "GetGame";

    // Liste temporaire en mémoire (sera remplacée par une DB plus tard)
    private static readonly List<Game> games = new()
    {
        new Game
        {
            Id = 1,
            Name = "The Legend of Zelda: Breath of the Wild",
            Genre = "Adventure",
            Price = 59.99M,
            ReleaseDate = new DateOnly(2017, 3, 3),
            ImageUrl = "https://placehold.co/100"
        },
        new Game
        {
            Id = 2,
            Name = "Super Mario Odyssey",
            Genre = "Platform",
            Price = 49.99M,
            ReleaseDate = new DateOnly(2017, 10, 27),
            ImageUrl = "https://placehold.co/100"
        },
        new Game
        {
            Id = 3,
            Name = "Elden Ring",
            Genre = "RPG",
            Price = 59.99M,
            ReleaseDate = new DateOnly(2022, 2, 25),
            ImageUrl = "https://placehold.co/100"
        }
    };

    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        // GET /games - Liste tous les jeux
        group.MapGet("/", () =>
            games.Select(game => new GameDto(
                game.Id,
                game.Name,
                game.Genre ?? "",
                game.Price,
                game.ReleaseDate,
                game.ImageUrl ?? ""
            )));

        // GET /games/{id} - Récupère un jeu par ID
        group.MapGet("/{id}", (int id) =>
        {
            Game? game = games.Find(g => g.Id == id);

            return game is not null
                ? Results.Ok(new GameDto(
                    game.Id,
                    game.Name,
                    game.Genre ?? "",
                    game.Price,
                    game.ReleaseDate,
                    game.ImageUrl ?? ""))
                : Results.NotFound();
        })
        .WithName(GetGameEndpointName);

        // POST /games - Crée un nouveau jeu
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            Game game = new()
            {
                Id = games.Count > 0 ? games.Max(g => g.Id) + 1 : 1,
                Name = newGame.Name,
                Genre = newGame.Genre,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate,
                ImageUrl = newGame.ImageUrl
            };

            games.Add(game);

            GameDto gameDto = new(
                game.Id,
                game.Name,
                game.Genre,
                game.Price,
                game.ReleaseDate,
                game.ImageUrl
            );

            return Results.CreatedAtRoute(
                GetGameEndpointName,
                new { id = game.Id },
                gameDto);
        });

        // PUT /games/{id} - Met à jour un jeu
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(g => g.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new Game
            {
                Id = id,
                Name = updatedGame.Name,
                Genre = updatedGame.Genre,
                Price = updatedGame.Price,
                ReleaseDate = updatedGame.ReleaseDate,
                ImageUrl = updatedGame.ImageUrl
            };

            return Results.NoContent();
        });

        // DELETE /games/{id} - Supprime un jeu
        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(g => g.Id == id);
            return Results.NoContent();
        });

        return group;
    }
}
