using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class ComboRepositorio : IComboRepositorio
{
    private readonly IConexionBD _conexion;
    public ComboRepositorio(IConexionBD conexion) => _conexion = conexion;

    public async Task<int> CrearAsync(Combo combo)
    {
        using var conn = _conexion.ObtenerConexion();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            var sql = @"INSERT INTO COMBOS (id_cadena, nombre, precio, imagen_url, disponible) 
                        VALUES (@IdCadena, @Nombre, @Precio, @ImagenUrl, @Disponible); 
                        SELECT LAST_INSERT_ID();";
            var idCombo = await conn.ExecuteScalarAsync<int>(sql, combo, transaction: trans);

            foreach (var comp in combo.Componentes)
            {
                await conn.ExecuteAsync(
                    "INSERT INTO COMBO_PRODUCTOS (id_combo, id_producto, cantidad) VALUES (@IdCombo, @IdProducto, @Cantidad)",
                    new { IdCombo = idCombo, comp.IdProducto, comp.Cantidad }, transaction: trans);
            }
            trans.Commit();
            return idCombo;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public async Task<bool> EditarAsync(int id, Combo combo)
    {
        using var conn = _conexion.ObtenerConexion();
        var sql = @"UPDATE COMBOS SET nombre=@Nombre, precio=@Precio, imagen_url=@ImagenUrl, disponible=@Disponible 
                    WHERE id_combo=@Id";
        var filas = await conn.ExecuteAsync(sql, new { combo.Nombre, combo.Precio, combo.ImagenUrl, combo.Disponible, Id = id });
        return filas > 0;
    }
}
