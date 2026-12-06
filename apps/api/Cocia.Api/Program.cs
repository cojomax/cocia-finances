using Cocia.Api;

var builder = AppHost.CreateBuilder(args);

builder.Services.AddInstitutions();
var app = builder.Build();

app.MapInstitutions();

app.MapGet("/", () => "Hello World!");

app.Run();
