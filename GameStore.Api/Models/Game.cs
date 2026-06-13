using GameStore.Api.Models;

namespace GameStore.api.Models;

public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public Genre? Genre { get; set; }

    // sometime we can just use the GenreId instead of using the Genre
    // Because its not nullable so a genre Id will always be there for a game
    public int GenreId { get; set; } 

    public decimal Price { get; set; }

    public DateOnly ReleaseDate {get; set;}
}