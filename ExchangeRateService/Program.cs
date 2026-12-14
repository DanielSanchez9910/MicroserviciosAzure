using ExchangeRateService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IExchangeRateService, InMemoryExchangeRateService>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler(); // errores inesperados: 500 sin detalles internos
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
