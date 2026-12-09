using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// Conexión
builder.Services.AddScoped<IConexionBD, ConexionBD>();

// Repositorios
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
builder.Services.AddScoped<ICadenaRepositorio, CadenaRepositorio>();
builder.Services.AddScoped<ICatalogoRepositorio, CatalogoRepositorio>();
builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();

var app = builder.Build();

app.UseHttpsRedirection();

// ✅ Endpoints
app.MapGet("/", () => "API McKingYa funcionando ✅");

// Cadenas
app.MapGet("/cadenas/activas", async (ICadenaRepositorio repo) => 
    await repo.ListarActivasAsync());

app.MapGet("/cadenas", async (ICadenaRepositorio repo) => 
    await repo.ListarTodasAsync());

app.MapGet("/cadenas/{id:int}", async (int id, ICadenaRepositorio repo) =>
{
    var cadena = await repo.ObtenerPorIdAsync(id);
    return cadena is not null ? Results.Ok(cadena) : Results.NotFound("Cadena no encontrada");
});

// Catálogo
app.MapGet("/cadenas/{idCadena:int}/catalogo", async (int idCadena, ICatalogoRepositorio repo, bool soloDisponibles = true) =>
{
    if (!await repo.ExisteCadenaAsync(idCadena))
        return Results.NotFound("Cadena no existe");
    
    var items = await repo.ObtenerPorCadenaAsync(idCadena, soloDisponibles);
    return Results.Ok(items);
});

app.MapGet("/cadenas/{idCadena:int}/buscar", async (int idCadena, string texto, ICatalogoRepositorio repo) =>
{
    if (!await repo.ExisteCadenaAsync(idCadena))
        return Results.NotFound("Cadena no existe");
    
    var item = await repo.BuscarItemAsync(idCadena, texto);
    return item is not null ? Results.Ok(item) : Results.NotFound("No se encontró el ítem");
});

// Pedidos
app.MapPost("/pedidos/registrar", async (
    McKingYa.Persistencia.Modelos.Pedido pedido, 
    IPedidoRepositorio pedidoRepo,
    IClienteRepositorio clienteRepo) =>
{
    if (!await clienteRepo.ExisteAsync(pedido.IdCliente))
        return Results.BadRequest("Cliente no existe");
    
    var resultado = await pedidoRepo.RegistrarPedidoAsync(pedido);
    return Results.Created($"/pedidos/{resultado.NroPedido}", new { NroPedido = resultado.NroPedido, Mensaje = resultado.Mensaje });
});

app.Run();
