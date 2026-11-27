// ============================================================
// RRRosi.MesaDePartes - CAPA DE DATOS: REPOSITORIO DE AUDITORÍA
// La fecha y hora la pone la base de datos (DEFAULT datetime('now','localtime')),
// no el programa: nadie puede "inventar" la hora desde C#.
// Autor: Juan Orlando Correa Flores
// ============================================================
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace RRRosi.MesaDePartes;

public class RepositorioAuditoria
{
    private readonly ConexionSqlite _conexion;

    public RepositorioAuditoria(ConexionSqlite conexion)
    {
        _conexion = conexion;
    }

    public void Registrar(string usuario, string accion, string detalle)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "INSERT INTO auditoria (usuario, accion, detalle) VALUES (@usuario, @accion, @detalle)";
                    comando.Parameters.AddWithValue("@usuario", usuario);
                    comando.Parameters.AddWithValue("@accion", accion);
                    comando.Parameters.AddWithValue("@detalle", detalle);
                    comando.ExecuteNonQuery();
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo registrar el evento de auditoría");
        }
    }

    // Los últimos eventos, del más reciente al más antiguo
    public List<EventoAuditoria> ObtenerUltimos(int cantidad)
    {
        List<EventoAuditoria> eventos = new List<EventoAuditoria>();
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT id, usuario, accion, detalle, fecha_hora FROM auditoria " +
                        "ORDER BY id DESC LIMIT @cantidad";
                    comando.Parameters.AddWithValue("@cantidad", cantidad);
                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            EventoAuditoria evento = new EventoAuditoria();
                            evento.Id = lector.GetInt32(0);
                            evento.Usuario = lector.GetString(1);
                            evento.Accion = lector.GetString(2);
                            evento.Detalle = lector.GetString(3);
                            evento.FechaHora = lector.GetString(4);
                            eventos.Add(evento);
                        }
                    }
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo leer la auditoría");
        }
        return eventos;
    }
}
