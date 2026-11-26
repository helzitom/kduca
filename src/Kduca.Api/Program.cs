using Kduca.Api.Endpoints;
using Kduca.Api.Errors;
using Kduca.Application;
using Kduca.Infrastructure;
using Kduca.Api.Time;

var builder = WebApplication.CreateBuilder(args);

//Tiempo
builder.Services.AddSingleton<TimeProvider>(new LimaTimeProvider());

// Cada capa registra sus propios servicios
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Errores y documentación
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ArgumentExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Migraciones al arrancar y manejo global de errores
app.Services.ApplyMigrations();
app.UseExceptionHandler();
app.MapOpenApi();

// Rutas agrupadas bajo /api
var api = app.MapGroup("/api");
api.MapSpaceEndpoints();
api.MapItemEndpoints();

app.Run();