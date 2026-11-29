// ============================================================
// AUTENTICACIÓN (v1.2 web): superadmin / admin / registrador
// + gestión de usuarios.
// Autor: Zinedine Michael Callirgos Cabanillas
// ============================================================

using System;
using System.Collections.Generic;

namespace RRRosi.MesaDePartes;

public class ServicioAutenticacion
{
    private const string UsuarioSuper = "superadmin";
    private const string ClaveSuper = "Super Rosi 2026";

    private const string UsuarioAdministrador = "admin";
    private const string ClaveAdministrador = "Admin Rosi 2026";

    private const string UsuarioRegistrador = "registrador";
    private const string ClaveRegistrador = "Registro Rosi 2026";

    private readonly RepositorioUsuarios _repositorio;
    private readonly ServicioAuditoria _auditoria;

    public ServicioAutenticacion(
        RepositorioUsuarios repositorio,
        ServicioAuditoria auditoria)
    {
        _repositorio = repositorio;
        _auditoria = auditoria;
    }

    public void CrearUsuariosIniciales()
    {
        if (_repositorio.Contar() > 0) return;

        CrearUsuario(UsuarioSuper, ClaveSuper, RolUsuario.SuperAdministrador);
        CrearUsuario(UsuarioAdministrador, ClaveAdministrador, RolUsuario.Administrador);
        CrearUsuario(UsuarioRegistrador, ClaveRegistrador, RolUsuario.Registrador);
    }

    private void CrearUsuario(string nombre, string clave, RolUsuario rol)
    {
        Usuario usuario = new Usuario();
        usuario.NombreUsuario = nombre;
        usuario.ClaveSal = SeguridadClaves.GenerarSal();
        usuario.ClaveHash = SeguridadClaves.CalcularHash(clave, usuario.ClaveSal);
        usuario.Rol = rol;

        _repositorio.Insertar(usuario);
    }

    public Usuario IniciarSesion(string nombreUsuario, string clave)
    {
        Usuario usuario = null;

        if (nombreUsuario != "" && clave != "")
        {
            usuario = _repositorio.ObtenerPorNombre(nombreUsuario);
        }

        if (usuario != null &&
            SeguridadClaves.Verificar(clave, usuario.ClaveSal, usuario.ClaveHash))
        {
            _auditoria.IntentarRegistrar(
                usuario.NombreUsuario,
                "LOGIN",
                "Inicio de sesión (" + usuario.Rol + ")");

            return usuario;
        }

        string intentado = nombreUsuario;

        if (intentado.Length > 30)
            intentado = intentado.Substring(0, 30);

        if (intentado == "")
            intentado = "(vacío)";

        _auditoria.IntentarRegistrar(
            intentado,
            "LOGIN_FALLIDO",
            "Credenciales incorrectas");

        return null;
    }

    // ---------- Gestión de usuarios (solo SuperAdministrador) ----------

    public List<Usuario> ListarUsuarios(Usuario actor)
    {
        if (!Permisos.PuedeRealizar(actor.Rol, AccionSistema.GestionarUsuarios))
            return null;

        return _repositorio.ObtenerTodos();
    }

    public ResultadoOperacion CrearUsuarioNuevo(
        Usuario actor, string nombre, string clave, string rolTexto)
    {
        if (!Permisos.PuedeRealizar(actor.Rol, AccionSistema.GestionarUsuarios))
            return ResultadoOperacion.Falla("Su rol no permite gestionar usuarios.");

        if (!Validaciones.ValidarNombreUsuario(nombre))
            return ResultadoOperacion.Falla(
                "Nombre inválido: 3 a 30 caracteres (letras, números, punto o guion bajo).");

        if (!Validaciones.ValidarClave(clave))
            return ResultadoOperacion.Falla(
                "La clave debe tener al menos 8 caracteres e incluir letras y números.");

        RolUsuario rol;

        if (!Enum.TryParse<RolUsuario>(rolTexto, true, out rol))
            return ResultadoOperacion.Falla("Rol inválido.");

        if (_repositorio.Existe(nombre.Trim()))
            return ResultadoOperacion.Falla(
                "El usuario '" + nombre.Trim() + "' ya existe.");

        CrearUsuario(nombre.Trim(), clave, rol);

        _auditoria.IntentarRegistrar(
            actor.NombreUsuario,
            "GESTION_USUARIOS",
            "Creó el usuario " + nombre.Trim());

        return ResultadoOperacion.Ok(
            "Usuario '" + nombre.Trim() + "' creado con rol " + rol + ".");
    }

    public ResultadoOperacion CambiarRol(
        Usuario actor, string nombre, string rolTexto)
    {
        if (!Permisos.PuedeRealizar(actor.Rol, AccionSistema.GestionarUsuarios))
            return ResultadoOperacion.Falla("Su rol no permite gestionar usuarios.");

        if (string.Equals(
            actor.NombreUsuario, nombre, StringComparison.OrdinalIgnoreCase))
            return ResultadoOperacion.Falla("No puedes cambiarte el rol a ti mismo.");

        RolUsuario rol;

        if (!Enum.TryParse<RolUsuario>(rolTexto, true, out rol))
            return ResultadoOperacion.Falla("Rol inválido.");

        if (!_repositorio.ActualizarRol(
            nombre, rol.ToString().ToUpperInvariant()))
            return ResultadoOperacion.Falla("El usuario no existe.");

        _auditoria.IntentarRegistrar(
            actor.NombreUsuario,
            "GESTION_USUARIOS",
            "Cambió el rol de " + nombre);

        return ResultadoOperacion.Ok(
            "Rol de '" + nombre + "' actualizado a " + rol + ".");
    }

    public ResultadoOperacion CambiarClave(
        Usuario actor, string nombre, string claveNueva)
    {
        if (!Permisos.PuedeRealizar(actor.Rol, AccionSistema.GestionarUsuarios))
            return ResultadoOperacion.Falla("Su rol no permite gestionar usuarios.");

        if (!Validaciones.ValidarClave(claveNueva))
            return ResultadoOperacion.Falla(
                "La clave debe tener al menos 8 caracteres e incluir letras y números.");

        string sal = SeguridadClaves.GenerarSal();
        string hash = SeguridadClaves.CalcularHash(claveNueva, sal);

        if (!_repositorio.ActualizarClave(nombre, hash, sal))
            return ResultadoOperacion.Falla("El usuario no existe.");

        _auditoria.IntentarRegistrar(
            actor.NombreUsuario,
            "GESTION_USUARIOS",
            "Cambió la clave de " + nombre);

        return ResultadoOperacion.Ok(
            "Clave de '" + nombre + "' actualizada.");
    }

    public ResultadoOperacion EliminarUsuario(Usuario actor, string nombre)
    {
        if (!Permisos.PuedeRealizar(actor.Rol, AccionSistema.GestionarUsuarios))
            return ResultadoOperacion.Falla("Su rol no permite gestionar usuarios.");

        string nombreLimpio = nombre.Trim();

        if (string.Equals(
            actor.NombreUsuario, nombreLimpio, StringComparison.OrdinalIgnoreCase))
            return ResultadoOperacion.Falla("No puedes eliminarte a ti mismo.");

        Usuario objetivo = _repositorio.ObtenerPorNombre(nombreLimpio);

        if (objetivo == null)
            return ResultadoOperacion.Falla("El usuario no existe.");

        // Nunca dejar el sistema sin ningún SuperAdministrador.
        if (objetivo.Rol == RolUsuario.SuperAdministrador &&
            _repositorio.ContarPorRol(
                RolUsuario.SuperAdministrador.ToString().ToUpperInvariant()) <= 1)
        {
            return ResultadoOperacion.Falla(
                "No se puede eliminar: es el último SuperAdministrador del sistema.");
        }

        if (!_repositorio.EliminarPorNombre(nombreLimpio))
            return ResultadoOperacion.Falla("El usuario no existe.");

        _auditoria.IntentarRegistrar(
            actor.NombreUsuario,
            "GESTION_USUARIOS",
            "Eliminó el usuario " + nombreLimpio);

        return ResultadoOperacion.Ok(
            "Usuario '" + nombreLimpio + "' eliminado correctamente.");
    }
}