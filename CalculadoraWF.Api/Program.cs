using CalculadoraWF.Business;
using CalculadoraWF.DataAccess;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'Default' en appsettings.json.");

builder.Services.AddSingleton(new MaterialRepository(connectionString));
builder.Services.AddScoped<MaterialService>();
builder.Services.AddControllers();

var app = builder.Build();

// Crea la base de datos y la tabla la primera vez que se ejecuta.
app.Services.GetRequiredService<MaterialRepository>().EnsureDatabase();

app.MapControllers();
app.Run();
