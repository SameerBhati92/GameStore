using Gamestore.Api.Endpoints;
using GameStore.Api.Data;

var builder = WebApplication.CreateBuilder(args);

var connString = "Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(connString);

builder.Services.AddValidation();
var app = builder.Build();

app.MaGameStoreEdnpoints();

app.Run();
