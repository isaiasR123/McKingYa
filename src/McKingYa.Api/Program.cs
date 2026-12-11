using McKingYa.Api.Endpoints;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Repositorios;
using McKingYa.Servicios;
using McKingYa.Servicios.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Conexión
builder.Services.AddScoped<IConexionBD, ConexionBD>();

// Repositorios
builder.Services.AddScoped<ICadenaRepositorio, CadenaRepositorio>();
builder.Services.AddScoped<ICatalogoRepositorio, CatalogoRepositorio>();
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
builder.Services.AddScoped<IComboRepositorio, ComboRepositorio>();  // ✅ FALTABA ESTE
builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();

// Servicios
builder.Services.AddScoped<ICadenaServicio, CadenaServicio>();
builder.Services.AddScoped<ICatalogoServicio, CatalogoServicio>();
builder.Services.AddScoped<ICategoriaServicio, CategoriaServicio>();
builder.Services.AddScoped<IProductoServicio, ProductoServicio>();
builder.Services.AddScoped<IComboServicio, ComboServicio>();  // ✅ FALTABA ESTE
builder.Services.AddScoped<IPedidoServicio, PedidoServicio>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ✅ REGISTRAMOS TODOS LOS ENDPOINTS
CadenasEndpoints.Map(app);
CatalogoEndpoints.Map(app);
CategoriasEndpoints.Map(app);
ProductosEndpoints.Map(app);
PedidosEndpoints.Map(app);
CombosEndpoints.Map(app);

app.Run();
