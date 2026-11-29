// ============================================================
// FARMACIA R&R ROSI - MESA DE PARTES DIGITAL (VERSIÓN WEB)
// Punto de entrada: arma las 3 capas y expone la API REST.
// El frontend (wwwroot) se sirve como archivos estáticos.
// Autor: Anthony Rene Terraz Terrones
// ============================================================
using RRRosi.MesaDePartes;
using RRRosi.MesaDePartes.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opciones =>
{
    opciones.Cookie.Name = "rrrosi.sesion";
    opciones.Cookie.HttpOnly = true;
    opciones.IdleTimeout = TimeSpan.FromMinutes(120);
});

// ---- Capa de datos ----
ConexionSqlite conexion = new ConexionSqlite(RutasProyecto.ObtenerRutaBaseDatos());
RepositorioFacturas repositorioFacturas = new RepositorioFacturas(conexion);
RepositorioUsuarios repositorioUsuarios = new RepositorioUsuarios(conexion);
RepositorioAuditoria repositorioAuditoria = new RepositorioAuditoria(conexion);
// ---- Capa de lógica ----
ServicioAuditoria servicioAuditoria = new ServicioAuditoria(repositorioAuditoria);
ServicioAutenticacion servicioAutenticacion = new ServicioAutenticacion(repositorioUsuarios, servicioAuditoria);
ServicioFacturas servicioFacturas = new ServicioFacturas(repositorioFacturas, servicioAuditoria);
// Crea tablas, siembra las 60 facturas y los 3 usuarios (solo la primera vez)
new InicializadorBaseDatos(conexion).Crear();
servicioAutenticacion.CrearUsuariosIniciales();

var app = builder.Build();
app.UseDefaultFiles();   // sirve wwwroot/index.html
app.UseStaticFiles();    // css, js, imágenes
app.UseSession();
RutasApi.Mapear(app, servicioAutenticacion, servicioFacturas, servicioAuditoria);
app.Run();