using QuotesApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

await app.Services.ApplyDatabaseMigrationsAsync();

app.MapQuoteEndpoints();
app.MapCollectionEndpoints();

app.Run();