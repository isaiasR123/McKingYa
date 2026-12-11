using McKingYa.Api.Dtos;
using McKingYa.Servicios.Interfaces;

namespace McKingYa.Api.Endpoints;

public static class CatalogoEndpoints
{
    public static void Map(WebApplication app)
    {
        var grupo = app.MapGroup("/api")
            .WithTags("Catalogo");

        // 02 GET /api/cadenas/{idCadena}/catalogo
        grupo.MapGet("/cadenas/{idCadena:int}/catalogo", (int idCadena, string? busqueda, int? idCategoria, ICatalogoServicio servicio) =>
        {
            var catalogo = servicio.ObtenerCatalogo(idCadena, busqueda, idCategoria);
            return Results.Ok(catalogo);
        })
        .WithName("ConsultarCatalogo");

        // 06 GET /api/admin/cadenas/{idCadena}/catalogo
        grupo.MapGet("/admin/cadenas/{idCadena:int}/catalogo", (int idCadena, ICatalogoServicio servicio) =>
        {
            var catalogoCompleto = servicio.ObtenerCatalogoCompleto(idCadena);
            return Results.Ok(catalogoCompleto);
        })
        .WithName("ConsultarCatalogoAdmin");
    }
}
