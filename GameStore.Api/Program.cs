using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

GamesEndpoints.MapGamesEndpoints(app);

app.Run();
