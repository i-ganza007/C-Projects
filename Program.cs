using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using GameStore.Api.Endpoints;
var builder = WebApplication.CreateBuilder(args); 
builder.Services.AddValidation(); // This is useful for adding user provided or framework provided services. 'Services' is not null here.
// Add to the builder if you're using external system resources or packages
builder.AddGameStoreDb();
var app = builder.Build();

app.MapGamesEndpoints();

app.MigrateDb(); // This is useful for adding user provided or framework provided services. 'Services' is not null here.

app.Run();
