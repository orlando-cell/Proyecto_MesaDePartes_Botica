// ============================================================
// RRRosi.MesaDePartes - CAPA DE DATOS: REPOSITORIO DE FACTURAS
// Cada método ejecuta UNA consulta SQL parametrizada:
//     SELECT ... WHERE ... ORDER BY ...   |   INSERT   |   UPDATE ... SET ... WHERE   |   DELETE ... WHERE
// Los valores viajan como parámetros (@nombre), nunca pegados al texto SQL:
// así se evita la inyección SQL.
// Autor: Juan Orlando Correa Flores
// ============================================================
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace RRRosi.MesaDePartes;

public class RepositorioFacturas
{
    private const string Columnas = "id, codigo, ruc, proveedor, fecha, observacion";

    // Consultas de ordenamiento por fecha: textos FIJOS (se muestran en pantalla al explicarlas).
    // El nombre de una columna no puede ir como parámetro, por eso hay una consulta por criterio
    // y el usuario solo elige entre ellas, nunca escribe SQL.
    public const string ConsultaFechaAscendente =
        "SELECT " + Columnas + " FROM facturas ORDER BY fecha ASC, id ASC";
    public const string ConsultaFechaDescendente =
        "SELECT " + Columnas + " FROM facturas ORDER BY fecha DESC, id DESC";

    private readonly ConexionSqlite _conexion;

    public RepositorioFacturas(ConexionSqlite conexion)
    {
        _conexion = conexion;
    }

    // Convierte la fila actual del lector en una Factura (el orden coincide con "Columnas")
    private Factura LeerFactura(SqliteDataReader lector)
    {
        Factura factura = new Factura();
        factura.Id = lector.GetInt32(0);
        factura.Codigo = lector.GetString(1);
        factura.Ruc = lector.GetString(2);
        factura.Proveedor = lector.GetString(3);
        factura.Fecha = lector.GetString(4);
        factura.Observacion = lector.GetString(5);
        return factura;
    }

    // Ejecuta una consulta SELECT fija (sin parámetros) y retorna todas sus filas
    private List<Factura> LeerLista(string consulta, string contexto)
    {
        List<Factura> facturas = new List<Factura>();
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = consulta;
                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            facturas.Add(LeerFactura(lector));
                        }
                    }
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, contexto);
        }
        return facturas;
    }

    // Todas las facturas en el orden en que fueron registradas
    public List<Factura> ObtenerTodas()
    {
        return LeerLista("SELECT " + Columnas + " FROM facturas ORDER BY id ASC",
            "No se pudieron leer las facturas");
    }

    // ORDER BY ejecutado por SQLite (usa el índice ix_facturas_fecha)
    public List<Factura> ObtenerOrdenadasPorFecha(bool ascendente)
    {
        if (ascendente)
        {
            return LeerLista(ConsultaFechaAscendente, "No se pudieron ordenar las facturas");
        }
        return LeerLista(ConsultaFechaDescendente, "No se pudieron ordenar las facturas");
    }

    // SELECT ... WHERE codigo = @codigo   (retorna null si no existe)
    public Factura ObtenerPorCodigo(string codigo)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT " + Columnas + " FROM facturas WHERE codigo = @codigo";
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return LeerFactura(lector);
                        }
                    }
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo buscar la factura");
        }
        return null;
    }

    // Código que recibirá la próxima factura: se calcula con la MISMA fórmula de la tabla,
    // a partir del último id usado (sqlite_sequence lo guarda por AUTOINCREMENT).
    public string ObtenerCodigoSiguiente()
    {
        string consulta =
            "SELECT " + string.Format(EsquemaSql.FormulaCodigo, "n") +
            " FROM (SELECT COALESCE((SELECT seq FROM sqlite_sequence WHERE name = 'facturas'), 0) + 1 AS n)";
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = consulta;
                    return Convert.ToString(comando.ExecuteScalar());
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo calcular el próximo código");
        }
    }

    // Nombre del proveedor más reciente asociado a un RUC (null si el RUC es nuevo)
    public string ObtenerProveedorPorRuc(string ruc)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT proveedor FROM facturas WHERE ruc = @ruc ORDER BY id DESC LIMIT 1";
                    comando.Parameters.AddWithValue("@ruc", ruc);
                    object resultado = comando.ExecuteScalar();
                    if (resultado == null || resultado is DBNull)
                    {
                        return null;
                    }
                    return Convert.ToString(resultado);
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo consultar el RUC");
        }
    }

    // INSERT: el id lo asigna AUTOINCREMENT y el código se calcula solo.
    // Si fecha u observación vienen vacías NO se incluyen en el INSERT: la base de datos
    // aplica sus valores por DEFAULT (fecha de hoy y 'Sin observaciones').
    // Retorna la factura guardada, ya con su Id y su Código.
    public Factura Insertar(Factura factura)
    {
        string columnas = "ruc, proveedor";
        string valores = "@ruc, @proveedor";
        if (factura.Fecha != "")
        {
            columnas += ", fecha";
            valores += ", @fecha";
        }
        if (factura.Observacion != "")
        {
            columnas += ", observacion";
            valores += ", @observacion";
        }

        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand insertar = conexion.CreateCommand())
                {
                    insertar.CommandText = "INSERT INTO facturas (" + columnas + ") VALUES (" + valores + ")";
                    insertar.Parameters.AddWithValue("@ruc", factura.Ruc);
                    insertar.Parameters.AddWithValue("@proveedor", factura.Proveedor);
                    if (factura.Fecha != "")
                    {
                        insertar.Parameters.AddWithValue("@fecha", factura.Fecha);
                    }
                    if (factura.Observacion != "")
                    {
                        insertar.Parameters.AddWithValue("@observacion", factura.Observacion);
                    }
                    insertar.ExecuteNonQuery();
                }

                // Se lee la fila recién creada (en la misma conexión) para conocer su código
                using (SqliteCommand leer = conexion.CreateCommand())
                {
                    leer.CommandText = "SELECT " + Columnas + " FROM facturas WHERE id = last_insert_rowid()";
                    using (SqliteDataReader lector = leer.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return LeerFactura(lector);
                        }
                    }
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo registrar la factura");
        }
        throw new ErrorPersistenciaException("La factura se guardó, pero no se pudo leer su código.", null);
    }

    // UPDATE facturas SET ... WHERE codigo = @codigo   (retorna false si el código no existe)
    // El código no se puede modificar: es la identidad de la factura.
    public bool Actualizar(string codigo, string ruc, string proveedor, string fecha, string observacion)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "UPDATE facturas SET ruc = @ruc, proveedor = @proveedor, fecha = @fecha, " +
                        "observacion = @observacion WHERE codigo = @codigo";
                    comando.Parameters.AddWithValue("@ruc", ruc);
                    comando.Parameters.AddWithValue("@proveedor", proveedor);
                    comando.Parameters.AddWithValue("@fecha", fecha);
                    comando.Parameters.AddWithValue("@observacion", observacion);
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo modificar la factura");
        }
    }

    // DELETE FROM facturas WHERE codigo = @codigo   (solo esa factura; false si no existe)
    public bool EliminarPorCodigo(string codigo)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "DELETE FROM facturas WHERE codigo = @codigo";
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo eliminar la factura");
        }
    }

    public int Contar()
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT COUNT(*) FROM facturas";
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo contar las facturas");
        }
    }
}
