using Cocia.Api;

var builder = AppHost.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInstitutions();

var app = builder.Build();

app.MapInstitutions();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "Hello World!");

app.Run();
