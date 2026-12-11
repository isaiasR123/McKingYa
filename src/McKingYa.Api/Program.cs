using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Repositorios;
using McKingYa.Persistencia.Modelos;
using McKingYa.Servicios;
using McKingYa.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Conexión
builder.Services.AddScoped<IConexionBD, ConexionBD>();

// Repositorios
builder.Services.AddScoped<ICadenaRepositorio, CadenaRepositorio>();
builder.Services.AddScoped<ICatalogoRepositorio, CatalogoRepositorio>();
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();

// SERVICIOS
builder.Services.AddScoped<ICadenaServicio, CadenaServicio>();
builder.Services.AddScoped<ICatalogoServicio, CatalogoServicio>();
builder.Services.AddScoped<ICategoriaServicio, CategoriaServicio>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
builder.Services.AddScoped<IProductoServicio, ProductoServicio>();

builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
builder.Services.AddScoped<IPedidoServicio, PedidoServicio>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API McKingYa funcionando ✅");

// 01 — GET /api/cadenas
app.MapGet("/api/cadenas", (ICadenaServicio servicio) =>
{
    return Results.Ok(servicio.ListarActivas());
})
.WithName("CadenasActivas");

// 02 — GET /api/cadenas/{id}/catalogo
app.MapGet("/api/cadenas/{idCadena:int}/catalogo", (int idCadena, ICatalogoServicio servicio, string? busqueda, int? idCategoria) =>
{
    try
    {
        var items = servicio.ObtenerPorCadena(idCadena, soloDisponibles: true);

        if (!string.IsNullOrWhiteSpace(busqueda))
            items = items.Where(i => i.GetType().GetProperty("Nombre")?.GetValue(i)?.ToString()?.Contains(busqueda, StringComparison.OrdinalIgnoreCase) == true).ToList();

        if (idCategoria.HasValue)
            items = items.Where(i => i.GetType().GetProperty("IdCategoria")?.GetValue(i)?.Equals(idCategoria.Value) == true).ToList();

        return Results.Ok(items);
    }
    catch (ArgumentException ex)
    {
        return Results.NotFound(new { mensaje = ex.Message });
    }
})
.WithName("CatalogoCadena");

// 03 — GET /api/admin/cadenas
app.MapGet("/api/admin/cadenas", (ICadenaServicio servicio) =>
{
    return Results.Ok(servicio.ListarTodas());
})
.WithName("TodasLasCadenas");

// 04 — POST /api/admin/cadenas
app.MapPost("/api/admin/cadenas", (Cadena cadena, ICadenaServicio servicio) =>
{
    try
    {
        var nuevoId = servicio.Crear(cadena);
        return Results.Created($"/api/admin/cadenas/{nuevoId}", new { id = nuevoId, mensaje = "Cadena creada correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.Accepts<Cadena>("application/json")
.WithName("CrearCadena");

// 05 — PATCH /api/admin/cadenas/{id}
app.MapPatch("/api/admin/cadenas/{idCadena:int}", (int idCadena, Cadena datos, ICadenaServicio servicio) =>
{
    try
    {
        var resultado = servicio.Editar(idCadena, datos.Nombre, datos.Activo);
        if (!resultado)
            return Results.NotFound(new { mensaje = "No se encontró la cadena" });

        return Results.Ok(new { mensaje = "Cadena editada correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.Accepts<Cadena>("application/json")
.WithName("EditarCadena");

// 06 — GET /api/admin/cadenas/{id}/catalogo
app.MapGet("/api/admin/cadenas/{idCadena:int}/catalogo", (int idCadena, ICatalogoServicio servicio) =>
{
    try
    {
        var items = servicio.ObtenerPorCadena(idCadena, soloDisponibles: false);
        return Results.Ok(items);
    }
    catch (ArgumentException ex)
    {
        return Results.NotFound(new { mensaje = ex.Message });
    }
})
.WithName("CatalogoAdmin");

// ✅ 07 — POST /api/admin/cadenas/{id}/categorias
app.MapPost("/api/admin/cadenas/{idCadena:int}/categorias", (int idCadena, Categoria categoria, ICategoriaServicio servicio) =>
{
    try
    {
        categoria.IdCadena = idCadena;
        var nuevoId = servicio.Crear(categoria);
        return Results.Created($"/api/admin/cadenas/{idCadena}/categorias/{nuevoId}", new { id = nuevoId, mensaje = "Categoría creada correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.Accepts<Categoria>("application/json")
.WithName("CrearCategoria");

// ✅ 08 — PATCH /api/admin/categorias/{id}
app.MapPatch("/api/admin/categorias/{idCategoria:int}", (int idCategoria, Categoria datos, ICategoriaServicio servicio) =>
{
    try
    {
        var resultado = servicio.Editar(idCategoria, datos.Nombre);
        if (!resultado)
            return Results.NotFound(new { mensaje = "No se encontró la categoría" });

        return Results.Ok(new { mensaje = "Categoría editada correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.Accepts<Categoria>("application/json")
.WithName("EditarCategoria");

// ✅ 09 — POST /api/admin/cadenas/{idCadena:int}/items
app.MapPost("/api/admin/cadenas/{idCadena:int}/items", (int idCadena, Producto producto, IProductoServicio servicio) =>
{
    try
    {
        producto.IdCadena = idCadena;
        var nuevoId = servicio.Crear(producto);
        return Results.Created($"/api/admin/cadenas/{idCadena}/items/{nuevoId}", new { id = nuevoId, mensaje = "Producto creado correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.Accepts<Producto>("application/json")
.WithName("CrearItem");

// ✅ 10 — PATCH /api/admin/items/{id}
app.MapPatch("/api/admin/items/{idProducto:int}", (int idProducto, Producto datos, IProductoServicio servicio) =>
{
    try
    {
        var resultado = servicio.Editar(idProducto, datos.Nombre, datos.Precio, datos.Disponible);
        if (!resultado)
            return Results.NotFound(new { mensaje = "No se encontró el producto" });

        return Results.Ok(new { mensaje = "Producto editado correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.Accepts<Producto>("application/json")
.WithName("EditarItem");

// ✅ 11 — POST /api/pedidos/vista-previa
app.MapPost("/api/pedidos/vista-previa", (List<PedidoLinea> lineas, IPedidoServicio servicio) =>
{
    try
    {
        var total = servicio.VistaPrevia(lineas);
        return Results.Ok(new { total });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.WithName("VistaPreviaPedido");

// ✅ 12 — POST /api/pedidos
app.MapPost("/api/pedidos", ([FromBody] PedidoCrearRequest solicitud, IPedidoServicio servicio) =>
{
    try
    {
        var nuevoId = servicio.Registrar(solicitud.Pedido, solicitud.Lineas);
        return Results.Created($"/api/pedidos/{nuevoId}", new { id = nuevoId, mensaje = "Pedido registrado correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.WithName("RegistrarPedido");


// ✅ 13 — GET /api/pedidos
app.MapGet("/api/pedidos", (int idCliente, IPedidoServicio servicio) =>
{
    var pedidos = servicio.ListarPedidosCliente(idCliente);
    return Results.Ok(pedidos);
})
.WithName("ListarPedidos");

// ✅ 14 — GET /api/pedidos/{id}
app.MapGet("/api/pedidos/{idPedido:int}", (int idPedido, IPedidoServicio servicio) =>
{
    var pedido = servicio.ObtenerPedido(idPedido);
    if(pedido == null)
        return Results.NotFound(new { mensaje = "No se encontró el pedido" });

    return Results.Ok(pedido);
})
.WithName("ObtenerPedido");

// ✅ AQUÍ RECIÉN VA app.Run();
app.Run();
