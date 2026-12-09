using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;
using McKingYa.Persistencia.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// Conexión
builder.Services.AddScoped<IConexionBD, ConexionBD>();

// Repositorios
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
builder.Services.AddScoped<ICadenaRepositorio, CadenaRepositorio>();
builder.Services.AddScoped<ICatalogoRepositorio, CatalogoRepositorio>();
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
builder.Services.AddScoped<IComboRepositorio, ComboRepositorio>();
builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ============== ENDPOINTS COMPLETOS ==============

// Inicio
app.MapGet("/", () => "API McKingYa funcionando ✅");

// ---------------- CADENAS ----------------
app.MapGet("/cadenas/activas", async (ICadenaRepositorio repo) => 
    await repo.ListarActivasAsync());

app.MapGet("/cadenas", async (ICadenaRepositorio repo) => 
    await repo.ListarTodasAsync());

app.MapGet("/cadenas/{id:int}", async (int id, ICadenaRepositorio repo) =>
{
    var cadena = await repo.ObtenerPorIdAsync(id);
    return cadena is not null ? Results.Ok(cadena) : Results.NotFound("Cadena no encontrada");
});

app.MapPost("/cadenas", async (Cadena cadena, ICadenaRepositorio repo) =>
{
    var id = await repo.CrearAsync(cadena);
    return Results.Created($"/cadenas/{id}", new { Id = id, Mensaje = "Cadena creada correctamente" });
});

app.MapPut("/cadenas/{id:int}", async (int id, Cadena cadena, ICadenaRepositorio repo) =>
{
    var ok = await repo.EditarAsync(id, cadena.Nombre, cadena.Activo);
    return ok ? Results.Ok("Cadena actualizada correctamente") : Results.NotFound("Cadena no encontrada");
});

// ---------------- CATÁLOGO ----------------
app.MapGet("/cadenas/{idCadena:int}/catalogo", async (int idCadena, ICatalogoRepositorio repo, bool soloDisponibles = true) =>
{
    if (!await repo.ExisteCadenaAsync(idCadena))
        return Results.NotFound("Cadena no existe");
    var items = await repo.ObtenerPorCadenaAsync(idCadena, soloDisponibles);
    return Results.Ok(items);
});

app.MapGet("/cadenas/{idCadena:int}/catalogo/buscar", async (int idCadena, string texto, ICatalogoRepositorio repo) =>
{
    if (!await repo.ExisteCadenaAsync(idCadena))
        return Results.NotFound("Cadena no existe");
    var item = await repo.BuscarItemAsync(idCadena, texto);
    return item is not null ? Results.Ok(item) : Results.NotFound("No se encontró el ítem");
});

// ---------------- CATEGORÍAS ----------------
app.MapPost("/cadenas/{idCadena:int}/categorias", async (int idCadena, Categoria categoria, ICategoriaRepositorio repo, ICatalogoRepositorio catalogoRepo) =>
{
    if (!await catalogoRepo.ExisteCadenaAsync(idCadena))
        return Results.NotFound("Cadena no existe");
    categoria.IdCadena = idCadena;
    var id = await repo.CrearAsync(categoria);
    return Results.Created($"/categorias/{id}", new { Id = id, Mensaje = "Categoría creada correctamente" });
});

// ---------------- PRODUCTOS ----------------
app.MapPost("/cadenas/{idCadena:int}/productos", async (int idCadena, Producto producto, IProductoRepositorio repo, ICatalogoRepositorio catalogoRepo) =>
{
    if (!await catalogoRepo.ExisteCadenaAsync(idCadena))
        return Results.NotFound("Cadena no existe");
    var id = await repo.CrearAsync(producto);
    return Results.Created($"/productos/{id}", new { Id = id, Mensaje = "Producto creado correctamente" });
});

app.MapPut("/productos/{id:int}", async (int id, Producto producto, IProductoRepositorio repo) =>
{
    var ok = await repo.EditarAsync(id, producto);
    return ok ? Results.Ok("Producto actualizado correctamente") : Results.NotFound("Producto no encontrado");
});

// ---------------- COMBOS ----------------
app.MapPost("/cadenas/{idCadena:int}/combos", async (int idCadena, Combo combo, IComboRepositorio repo, ICatalogoRepositorio catalogoRepo) =>
{
    if (!await catalogoRepo.ExisteCadenaAsync(idCadena))
        return Results.NotFound("Cadena no existe");
    combo.IdCadena = idCadena;
    var id = await repo.CrearAsync(combo);
    return Results.Created($"/combos/{id}", new { Id = id, Mensaje = "Combo creado correctamente" });
});

app.MapPut("/combos/{id:int}", async (int id, Combo combo, IComboRepositorio repo) =>
{
    var ok = await repo.EditarAsync(id, combo);
    return ok ? Results.Ok("Combo actualizado correctamente") : Results.NotFound("Combo no encontrado");
});

// ---------------- CLIENTES ----------------
app.MapGet("/clientes/{id:int}", async (int id, IClienteRepositorio repo) =>
{
    var cliente = await repo.ObtenerPorIdAsync(id);
    return cliente is not null ? Results.Ok(cliente) : Results.NotFound("Cliente no encontrado");
});

// ---------------- PEDIDOS ----------------
app.MapGet("/pedidos", async (int clienteId, IPedidoRepositorio repo) =>
{
    var pedidos = await repo.ListarPorClienteAsync(clienteId);
    return Results.Ok(pedidos);
});

app.MapPost("/pedidos", async (Pedido pedido, IPedidoRepositorio pedidoRepo, IClienteRepositorio clienteRepo) =>
{
    if (!await clienteRepo.ExisteAsync(pedido.IdCliente))
        return Results.BadRequest("Cliente no existe");
    var resultado = await pedidoRepo.RegistrarPedidoAsync(pedido);
    return Results.Created($"/pedidos/{resultado.NroPedido}", new { NroPedido = resultado.NroPedido, Mensaje = resultado.Mensaje });
});

app.Run();
