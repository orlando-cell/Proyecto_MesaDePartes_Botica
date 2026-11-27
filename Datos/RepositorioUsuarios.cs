// ============================================================
// REPOSITORIO DE USUARIOS (v1.2 web): agrega listar y actualizar para la gestión.
// Autor: Juan Orlando Correa Flores
// ============================================================
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
namespace RRRosi.MesaDePartes;
public class RepositorioUsuarios
{
    private readonly ConexionSqlite _conexion;
    public RepositorioUsuarios(ConexionSqlite conexion) { _conexion = conexion; }

    private Usuario LeerUsuario(SqliteDataReader lector)
    {
        Usuario usuario = new Usuario();
        usuario.Id = lector.GetInt32(0);
        usuario.NombreUsuario = lector.GetString(1);
        usuario.ClaveHash = lector.GetString(2);
        usuario.ClaveSal = lector.GetString(3);
        RolUsuario rol;
        if (!Enum.TryParse<RolUsuario>(lector.GetString(4), true, out rol))
        {
            rol = RolUsuario.Registrador;   // rol desconocido = el más limitado
        }
        usuario.Rol = rol;
        return usuario;
    }

    public Usuario ObtenerPorNombre(string nombreUsuario)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT id, usuario, clave_hash, clave_sal, rol FROM usuarios WHERE usuario = @usuario";
                    comando.Parameters.AddWithValue("@usuario", nombreUsuario);
                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read()) return LeerUsuario(lector);
                    }
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo consultar el usuario");
        }
        return null;
    }

    public List<Usuario> ObtenerTodos()
    {
        List<Usuario> usuarios = new List<Usuario>();
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT id, usuario, clave_hash, clave_sal, rol FROM usuarios ORDER BY id";
                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read()) usuarios.Add(LeerUsuario(lector));
                    }
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudieron listar los usuarios");
        }
        return usuarios;
    }

    public bool Existe(string nombreUsuario)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario";
                    comando.Parameters.AddWithValue("@usuario", nombreUsuario);
                    return Convert.ToInt64(comando.ExecuteScalar()) > 0;
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo verificar el usuario");
        }
    }

    public void Insertar(Usuario usuario)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "INSERT INTO usuarios (usuario, clave_hash, clave_sal, rol) VALUES (@usuario, @hash, @sal, @rol)";
                    comando.Parameters.AddWithValue("@usuario", usuario.NombreUsuario);
                    comando.Parameters.AddWithValue("@hash", usuario.ClaveHash);
                    comando.Parameters.AddWithValue("@sal", usuario.ClaveSal);
                    comando.Parameters.AddWithValue("@rol", usuario.Rol.ToString().ToUpperInvariant());
                    comando.ExecuteNonQuery();
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo crear el usuario");
        }
    }

    public bool ActualizarRol(string nombreUsuario, string rol)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "UPDATE usuarios SET rol = @rol WHERE usuario = @usuario";
                    comando.Parameters.AddWithValue("@rol", rol);
                    comando.Parameters.AddWithValue("@usuario", nombreUsuario);
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo actualizar el rol");
        }
    }

    public bool ActualizarClave(string nombreUsuario, string hash, string sal)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "UPDATE usuarios SET clave_hash = @hash, clave_sal = @sal WHERE usuario = @usuario";
                    comando.Parameters.AddWithValue("@hash", hash);
                    comando.Parameters.AddWithValue("@sal", sal);
                    comando.Parameters.AddWithValue("@usuario", nombreUsuario);
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo actualizar la clave");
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
                    comando.CommandText = "SELECT COUNT(*) FROM usuarios";
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo contar los usuarios");
        }
    }

    // DELETE FROM usuarios WHERE usuario = @usuario   (false si no existe)
    public bool EliminarPorNombre(string nombreUsuario)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "DELETE FROM usuarios WHERE usuario = @usuario";
                    comando.Parameters.AddWithValue("@usuario", nombreUsuario);
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo eliminar el usuario");
        }
    }

    // Cuántos usuarios hay con un rol dado (para proteger al último SuperAdministrador)
    public int ContarPorRol(string rol)
    {
        try
        {
            using (SqliteConnection conexion = _conexion.Abrir())
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT COUNT(*) FROM usuarios WHERE rol = @rol";
                    comando.Parameters.AddWithValue("@rol", rol);
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }
        catch (SqliteException error)
        {
            throw ConexionSqlite.Traducir(error, "No se pudo contar los usuarios del rol");
        }
    }
}