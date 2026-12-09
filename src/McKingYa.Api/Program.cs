using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// Registrar conexión y repositorios
builder.Services.AddScoped<IConexionBD, ConexionBD>();
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
// ↓ Agregá estas dos líneas ↓
builder.Services.AddScoped<ICadenaRepositorio, CadenaRepositorio>();
builder.Services.AddScoped<ICatalogoRepositorio, CatalogoRepositorio>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/", () => "API McKingYa funcionando ✅");

app.Run();
