// ============================================================
// RRRosi.MesaDePartes - CAPA DE DATOS
// Crea las tablas e índices si no existen y siembra las 60 facturas de prueba
// cuando la tabla de facturas está vacía.
// Autor: Juan Orlando Correa Flores
// ============================================================
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace RRRosi.MesaDePartes;

public class InicializadorBaseDatos
{
    private readonly ConexionSqlite _conexion;

    public InicializadorBaseDatos(ConexionSqlite conexion)
    {
        _conexion = conexion;
    }

    public void Crear()
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                foreach (string instruccion in EsquemaSql.Instrucciones)
                {
                    using (SqliteCommand comando = conexion.CreateCommand())
                    {
                        comando.CommandText = instruccion;
                        comando.ExecuteNonQuery();
                    }
                }

                if (ContarFacturas(conexion) == 0)
                {
                    SembrarFacturas(conexion);
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo inicializar la base de datos");
        }
    }

    private long ContarFacturas(SqliteConnection conexion)
    {
        using (SqliteCommand contar = conexion.CreateCommand())
        {
            contar.CommandText = "SELECT COUNT(*) FROM facturas";
            return Convert.ToInt64(contar.ExecuteScalar());
        }
    }

    // Inserta las 60 facturas dentro de UNA transacción: o se guardan todas o ninguna.
    // Si algo falla antes de Commit, al salir del "using" se hace rollback automático.
    private void SembrarFacturas(SqliteConnection conexion)
    {
        List<Factura> datos = DatosDePrueba.Generar();

        using (SqliteTransaction transaccion = conexion.BeginTransaction())
        {
            foreach (Factura factura in datos)
            {
                using (SqliteCommand insertar = conexion.CreateCommand())
                {
                    insertar.Transaction = transaccion;
                    insertar.CommandText =
                        "INSERT INTO facturas (id, ruc, proveedor, fecha, observacion) " +
                        "VALUES (@id, @ruc, @proveedor, @fecha, @observacion)";
                    insertar.Parameters.AddWithValue("@id", factura.Id);
                    insertar.Parameters.AddWithValue("@ruc", factura.Ruc);
                    insertar.Parameters.AddWithValue("@proveedor", factura.Proveedor);
                    insertar.Parameters.AddWithValue("@fecha", factura.Fecha);
                    insertar.Parameters.AddWithValue("@observacion", factura.Observacion);
                    insertar.ExecuteNonQuery();
                }
            }
            transaccion.Commit();
        }
    }
}
