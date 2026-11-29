// ============================================================
// API REST (v1.2 web): el frontend consume estos endpoints con fetch().
// La sesión vive en el servidor (cookie); el navegador nunca ve hashes ni claves.
// Autor: Anthony Rene Terraz Terrones
// ============================================================
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
namespace RRRosi.MesaDePartes.Api;

public static class RutasApi
{
    public static void Mapear(WebApplication app, ServicioAutenticacion autenticacion,
        ServicioFacturas facturas, ServicioAuditoria auditoria)
    {
        // ---------------- SESIÓN ----------------
        app.MapPost("/api/login", (HttpContext ctx, DatosLogin cuerpo) =>
        {
            string usuario = cuerpo.Usuario ?? "";
            string clave = cuerpo.Clave ?? "";
            if (!Validaciones.ValidarNombreUsuario(usuario))
                return Results.Json(new { exito = false,
                    mensaje = "Usuario inválido: 3 a 30 caracteres, sin espacios." }, statusCode: 400);
            if (!Validaciones.ValidarClave(clave))
                return Results.Json(new { exito = false,
                    mensaje = "Contraseña inválida: mínimo 15 caracteres, sin caracteres de control." }, statusCode: 400);
            Usuario usuarioAutenticado = autenticacion.IniciarSesion(usuario, clave);
            if (usuarioAutenticado == null)
                return Results.Json(new { exito = false, mensaje = "Usuario o contraseña incorrectos." }, statusCode: 401);
            ctx.Session.SetString("usuario", usuarioAutenticado.NombreUsuario);
            ctx.Session.SetString("rol", usuarioAutenticado.Rol.ToString());
            return Results.Json(new { exito = true, nombre = usuarioAutenticado.NombreUsuario, rol = usuarioAutenticado.Rol.ToString() });
        });

        app.MapPost("/api/logout", (HttpContext ctx) =>
        {
            Usuario u = UsuarioActual(ctx);
            if (u != null) auditoria.IntentarRegistrar(u.NombreUsuario, "LOGOUT", "Cierre de sesión");
            ctx.Session.Clear();
            return Results.Json(new { exito = true });
        });

        app.MapGet("/api/sesion", (HttpContext ctx) =>
        {
            Usuario u = UsuarioActual(ctx);
            if (u == null) return Results.Json(new { autenticado = false });
            return Results.Json(new { autenticado = true, nombre = u.NombreUsuario, rol = u.Rol.ToString() });
        });

        // ---------------- FACTURAS ----------------
        app.MapGet("/api/facturas", (HttpContext ctx) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            if (!Permisos.PuedeRealizar(u.Rol, AccionSistema.Listar))
                return Results.Json(new { error = "Acceso denegado" }, statusCode: 403);
            List<Factura> todas = facturas.ListarTodas();
            return Results.Json(new { total = todas.Count, facturas = todas });
        });

        app.MapGet("/api/facturas/siguiente-codigo", (HttpContext ctx) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            return Results.Json(new { codigo = facturas.ObtenerCodigoSiguiente() });
        });

        app.MapGet("/api/facturas/proveedor-por-ruc", (HttpContext ctx, string ruc) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            return Results.Json(new { proveedor = facturas.ObtenerProveedorPorRuc(ruc) });
        });

        app.MapPost("/api/facturas", (HttpContext ctx, DatosFactura cuerpo) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            ResultadoOperacion r = facturas.Registrar(u, cuerpo.Ruc ?? "", cuerpo.Proveedor ?? "",
                cuerpo.Fecha ?? "", cuerpo.Observacion ?? "");
            if (!r.Exito) return Results.Json(new { exito = false, mensaje = r.Mensaje }, statusCode: 400);
            return Results.Json(new { exito = true, mensaje = r.Mensaje, codigo = r.Dato });
        });

        app.MapGet("/api/facturas/buscar", (HttpContext ctx, string tipo, string texto) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            if (!Permisos.PuedeRealizar(u.Rol, AccionSistema.Buscar))
                return Results.Json(new { error = "Acceso denegado" }, statusCode: 403);
            if (tipo == "codigo")
            {
                Factura f = facturas.BuscarPorCodigo(u, texto ?? "");
                List<Factura> lista = new List<Factura>();
                if (f != null) lista.Add(f);
                return Results.Json(new { total = lista.Count, facturas = lista });
            }
            List<Factura> resultados = facturas.BuscarPorProveedor(u, texto ?? "");
            return Results.Json(new { total = resultados.Count, facturas = resultados });
        });

        app.MapGet("/api/facturas/ordenar", (HttpContext ctx, string criterio) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            if (!Permisos.PuedeRealizar(u.Rol, AccionSistema.Ordenar))
                return Results.Json(new { error = "Acceso denegado" }, statusCode: 403);
            CriterioOrden c;
            if (!Enum.TryParse<CriterioOrden>(criterio, true, out c))
                return Results.Json(new { error = "Criterio inválido" }, statusCode: 400);
            ResultadoListado l = facturas.ListarOrdenadas(c);
            return Results.Json(new { metodo = l.Metodo, consultaSql = l.ConsultaSql,
                milisegundos = l.Milisegundos, total = l.Facturas.Count, facturas = l.Facturas });
        });

        app.MapPut("/api/facturas/{codigo}", (HttpContext ctx, string codigo, DatosFactura cuerpo) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            ResultadoOperacion r = facturas.Modificar(u, codigo, cuerpo.Ruc ?? "", cuerpo.Proveedor ?? "",
                cuerpo.Fecha ?? "", cuerpo.Observacion ?? "");
            if (!r.Exito) return Results.Json(new { exito = false, mensaje = r.Mensaje }, statusCode: 400);
            return Results.Json(new { exito = true, mensaje = r.Mensaje });
        });

        app.MapDelete("/api/facturas/{codigo}", (HttpContext ctx, string codigo) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            ResultadoOperacion r = facturas.Eliminar(u, codigo);
            if (!r.Exito) return Results.Json(new { exito = false, mensaje = r.Mensaje }, statusCode: 400);
            return Results.Json(new { exito = true, mensaje = r.Mensaje });
        });

        // ---------------- EXCEL (siempre se genera al momento: nunca queda desactualizado) ----------------
        app.MapGet("/api/exportar", (HttpContext ctx, int? cantidad) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            ResultadoOperacion r = facturas.Exportar(u, cantidad ?? 0);
            if (!r.Exito) return Results.Json(new { exito = false, mensaje = r.Mensaje }, statusCode: 400);
            byte[] bytes = File.ReadAllBytes(r.Dato);
            return Results.File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                Path.GetFileName(r.Dato));
        });

        // ---------------- AUDITORÍA ----------------
        app.MapGet("/api/auditoria", (HttpContext ctx, int? cantidad) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            List<EventoAuditoria> eventos = auditoria.ObtenerUltimos(u, cantidad ?? 30);
            if (eventos == null) return Results.Json(new { error = "Acceso denegado" }, statusCode: 403);
            return Results.Json(new { eventos = eventos });
        });

        // ---------------- USUARIOS (solo SuperAdministrador) ----------------
        app.MapGet("/api/usuarios", (HttpContext ctx) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            List<Usuario> lista = autenticacion.ListarUsuarios(u);
            if (lista == null) return Results.Json(new { error = "Acceso denegado" }, statusCode: 403);
            return Results.Json(new { usuarios = lista });
        });

        app.MapPost("/api/usuarios", (HttpContext ctx, DatosUsuario cuerpo) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            ResultadoOperacion r = autenticacion.CrearUsuarioNuevo(u, cuerpo.Usuario ?? "", cuerpo.Clave ?? "", cuerpo.Rol ?? "");
            if (!r.Exito) return Results.Json(new { exito = false, mensaje = r.Mensaje }, statusCode: 400);
            return Results.Json(new { exito = true, mensaje = r.Mensaje });
        });

        app.MapPut("/api/usuarios/{nombre}/rol", (HttpContext ctx, string nombre, DatosRol cuerpo) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            ResultadoOperacion r = autenticacion.CambiarRol(u, nombre, cuerpo.Rol ?? "");
            if (!r.Exito) return Results.Json(new { exito = false, mensaje = r.Mensaje }, statusCode: 400);
            return Results.Json(new { exito = true, mensaje = r.Mensaje });
        });

        app.MapPut("/api/usuarios/{nombre}/clave", (HttpContext ctx, string nombre, DatosClave cuerpo) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            ResultadoOperacion r = autenticacion.CambiarClave(u, nombre, cuerpo.Clave ?? "");
            if (!r.Exito) return Results.Json(new { exito = false, mensaje = r.Mensaje }, statusCode: 400);
            return Results.Json(new { exito = true, mensaje = r.Mensaje });
        });

        app.MapDelete("/api/usuarios/{nombre}", (HttpContext ctx, string nombre) =>
        {
            Usuario u = UsuarioActual(ctx); if (u == null) return Results.Unauthorized();
            ResultadoOperacion r = autenticacion.EliminarUsuario(u, nombre);
            if (!r.Exito) return Results.Json(new { exito = false, mensaje = r.Mensaje }, statusCode: 400);
            return Results.Json(new { exito = true, mensaje = r.Mensaje });
        });
    }

    // Reconstruye el usuario desde la sesión del servidor
    private static Usuario UsuarioActual(HttpContext ctx)
    {
        string nombre = ctx.Session.GetString("usuario");
        string rol = ctx.Session.GetString("rol");
        if (nombre == null || rol == null) return null;
        RolUsuario rolEnum;
        if (!Enum.TryParse<RolUsuario>(rol, true, out rolEnum)) return null;
        Usuario usuario = new Usuario();
        usuario.NombreUsuario = nombre;
        usuario.Rol = rolEnum;
        return usuario;
    }
}

// Clases para recibir JSON del navegador
public class DatosLogin { public string Usuario { get; set; } = ""; public string Clave { get; set; } = ""; }
public class DatosFactura { public string Ruc { get; set; } = ""; public string Proveedor { get; set; } = ""; public string Fecha { get; set; } = ""; public string Observacion { get; set; } = ""; }
public class DatosUsuario { public string Usuario { get; set; } = ""; public string Clave { get; set; } = ""; public string Rol { get; set; } = ""; }
public class DatosRol { public string Rol { get; set; } = ""; }
public class DatosClave { public string Clave { get; set; } = ""; }