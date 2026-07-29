using GameStore.Api.Dtos;
namespace GameStore.Api.Endpoints;


public static class GamesEndpoints
{
    private static readonly List<GameDTO> games =new() {
    new(1,"Street Fighter II","Fighting",19.99M,new DateOnly(1992,7,15)),
    new(2,"Final Fantasy VII Rebirth","RPG",69.99M,new DateOnly(2024,2,19)),
    new(3, "Resident Evil 4", "Action-adventure", 49.99M, new DateOnly(2023, 3, 24))
};

public static void MapGamesEndpoints(this WebApplication app) // extension method that's called  on the app . 
    {
        var group = app.MapGroup("/games"); // helps to group the routes undder one name ;
        group.MapGet("/", () => games);

group.MapGet("/{id}",(int id)=>games.Find(x=>x.Id == id)).WithName("GetGame");

group.MapPost("/",(CreateGameDTO newGame) =>
{
    var ( name,genre,price,releaseDate) = newGame;
    GameDTO game = new(games.Count + 1, name,genre,price,releaseDate);
    games.Add(game);
    return Results.CreatedAtRoute("GetGame",new {id=game.Id},game); // use Results when you want control over the response , headers , redirects etc 

});

group.MapPut("/{id}",(int id,UpdateGameDTO updated) =>
{
    var (Name,Genre,Price,ReleaseDate) = updated;
    int idx = games.FindIndex(x=>x.Id == id);
    games[idx] = new GameDTO(id, Name, Genre, Price, ReleaseDate);
    Results.NoContent();
});

group.MapDelete("/{id}", (int id) =>
{
    games.RemoveAll(x=>x.Id == id);
    return Results.Ok($"Resource{id} removed");
});
    }
}