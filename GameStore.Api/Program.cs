using Gamestore.Api.Endpoints;
using GameStore.Api.Data;
using GameStore.Api.Models;

var builder = WebApplication.CreateBuilder(args);





builder.Services.AddValidation();
builder.AddGameStoreDB();
var app = builder.Build();

app.MaGameStoreEdnpoints();

app.MigrateDb();

app.Run();
