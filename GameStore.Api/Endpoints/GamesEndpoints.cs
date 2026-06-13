using GameStore.Api.Dtos;

namespace Gamestore.Api.Endpoints;

public static class GameEndpoints {
    const string GetGameEndpointName = "GetGame";
    private static readonly List<GameDto> games = 
    [
        new (1, "The Legend of Zelda: Breath of the Wild", "Action-Adventure", 59.99m, new DateOnly(2017, 3, 3)),
        new (2, "Super Mario Odyssey", "Platformer", 49.99m, new DateOnly(2017, 10, 27)),
        new (3, "Red Dead Redemption 2", "Action", 59.99m, new DateOnly(2018, 10, 26)),
        new (4, "The Witcher 3: Wild Hunt", "RPG", 39.99m, new DateOnly(2015, 5, 19)),
    ];

    public static void MaGameStoreEdnpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
                
        // GET /games
        group.MapGet("/", () => games);

        // Get /games/{id}
        group.MapGet("/{id}", (int id) =>
        {
            var game = games.Find(game => game.Id == id);
            return game is not null ? Results.Ok(game) : Results.NotFound();
        })
            .WithName(GetGameEndpointName);

        // POST /games
        group.MapPost("/", (CreateGameDto newGame) => {
            GameDto game = new(
                games.Count +1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate
            );

            games.Add(game);
            return Results.CreatedAtRoute(GetGameEndpointName, new{id=game.Id}, game);
        });

        // Put /games/{id}
        group.MapPut("/{id}", (int id, UpdateGameDto updateGame) =>
        {     var index = games.FindIndex(g => g.Id == id);
            if (index == -1) {
                return Results.NotFound();
            }
            games[index] = new GameDto(
                id,
                updateGame.Name,
                updateGame.Genre,
                updateGame.Price,
                updateGame.RealeaseDate
            );
            return Results.NoContent();

        });

        // Delete /games/{id}
        group.MapDelete("/{id}", (int id) => {
        
            games.RemoveAll(game => game.Id == id);
            return Results.NoContent();
        });
    }
}