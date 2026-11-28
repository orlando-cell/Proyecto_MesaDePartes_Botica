// ============================================================
// CASOS DE USO DE FACTURAS (v1.2 web): permisos -> validación -> datos -> auditoría.
// Esta capa NO usa Console: la presentación ahora es la API + el navegador.
// Autor: Alvaro Leandro Gutierrez Carranza
// ============================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
namespace RRRosi.MesaDePartes;
public class ServicioFacturas
{
    private readonly RepositorioFacturas _repositorio;
    private readonly ServicioAuditoria _auditoria;

    public ServicioFacturas(RepositorioFacturas repositorio, ServicioAuditoria auditoria)
    {
        _repositorio = repositorio;
        _auditoria = auditoria;
    }

    private string Auditar(Usuario usuario, string accion, string detalle)
    {
        if (_auditoria.IntentarRegistrar(usuario.NombreUsuario, accion, detalle)) return "";
        return " Advertencia: no se pudo guardar el evento en la auditoría.";
    }

    public int Contar() { return _repositorio.Contar(); }
    public string ObtenerCodigoSiguiente() { return _repositorio.ObtenerCodigoSiguiente(); }
    public string ObtenerProveedorPorRuc(string ruc) { return _repositorio.ObtenerProveedorPorRuc(ruc.Trim()); }
    public Factura ObtenerFactura(string codigo) { return _repositorio.ObtenerPorCodigo(codigo.Trim().ToUpperInvariant()); }

    public ResultadoOperacion Registrar(Usuario usuario, string ruc, string proveedor, string fecha, string observacion)
    {
        if (!Permisos.PuedeRealizar(usuario.Rol, AccionSistema.Registrar))
            return ResultadoOperacion.Falla("Su rol no permite registrar facturas.");
        if (!Validaciones.ValidarRuc(ruc))
            return ResultadoOperacion.Falla("RUC inválido: 11 dígitos, prefijo 10/15/17/20 y sin '00'.");
        if (!Validaciones.ValidarProveedor(proveedor))
            return ResultadoOperacion.Falla("Proveedor inválido: 3 a 100 caracteres, solo letras (sin números).");
        string fechaNormalizada;
        if (!Validaciones.ValidarFecha(fecha, out fechaNormalizada))
            return ResultadoOperacion.Falla("Fecha inválida: use DD-MM-AAAA o AAAA-MM-DD, entre 01-01-1999 y hoy.");
        if (!Validaciones.ValidarObservacion(observacion))
            return ResultadoOperacion.Falla("Observación inválida: máximo 60 caracteres, sin números y mínimo 2 palabras.");
        Factura nueva = new Factura(ruc.Trim(), proveedor.Trim(), fechaNormalizada, observacion.Trim());
        Factura guardada = _repositorio.Insertar(nueva);
        string aviso = Auditar(usuario, "INSERTAR", "Factura " + guardada.Codigo);
        ResultadoOperacion resultado = ResultadoOperacion.Ok("Factura registrada con el código " + guardada.Codigo + "." + aviso);
        resultado.Dato = guardada.Codigo;
        return resultado;
    }

    public Factura BuscarPorCodigo(Usuario usuario, string codigo)
    {
        string codigoLimpio = codigo.Trim().ToUpperInvariant();
        Factura encontrada = _repositorio.ObtenerPorCodigo(codigoLimpio);
        Auditar(usuario, "BUSCAR", "Por código " + codigoLimpio + ": " + (encontrada == null ? 0 : 1) + " resultado(s)");
        return encontrada;
    }

    public List<Factura> BuscarPorProveedor(Usuario usuario, string texto)
    {
        List<Factura> todas = _repositorio.ObtenerTodas();
        List<Factura> resultados = BusquedaFacturas.BuscarPorProveedor(todas, texto);
        Auditar(usuario, "BUSCAR", "Por proveedor: " + resultados.Count + " resultado(s)");
        return resultados;
    }

    public List<Factura> ListarTodas() { return _repositorio.ObtenerTodas(); }

    public ResultadoListado ListarOrdenadas(CriterioOrden criterio)
    {
        ResultadoListado resultado = new ResultadoListado();
        Stopwatch cronometro = Stopwatch.StartNew();
        switch (criterio)
        {
            case CriterioOrden.FechaAscendente:
                resultado.Facturas = _repositorio.ObtenerOrdenadasPorFecha(true);
                resultado.Metodo = "Base de datos SQLite (ORDER BY)";
                resultado.ConsultaSql = RepositorioFacturas.ConsultaFechaAscendente;
                break;
            case CriterioOrden.FechaDescendente:
                resultado.Facturas = _repositorio.ObtenerOrdenadasPorFecha(false);
                resultado.Metodo = "Base de datos SQLite (ORDER BY)";
                resultado.ConsultaSql = RepositorioFacturas.ConsultaFechaDescendente;
                break;
            case CriterioOrden.ProveedorAscendente:
                resultado.Facturas = OrdenamientoFacturas.OrdenarPorProveedorMerge(_repositorio.ObtenerTodas(), true);
                resultado.Metodo = "Algoritmo Merge Sort en C# (en memoria, O(n log n))";
                break;
            default:
                resultado.Facturas = OrdenamientoFacturas.OrdenarPorProveedorMerge(_repositorio.ObtenerTodas(), false);
                resultado.Metodo = "Algoritmo Merge Sort en C# (en memoria, O(n log n))";
                break;
        }
        cronometro.Stop();
        resultado.Milisegundos = cronometro.Elapsed.TotalMilliseconds;
        return resultado;
    }

    public ResultadoOperacion Modificar(Usuario usuario, string codigo, string ruc, string proveedor, string fecha, string observacion)
    {
        if (!Permisos.PuedeRealizar(usuario.Rol, AccionSistema.Modificar))
            return ResultadoOperacion.Falla("Su rol no permite modificar facturas.");
        if (!Validaciones.ValidarRuc(ruc))
            return ResultadoOperacion.Falla("RUC inválido: 11 dígitos, prefijo 10/15/17/20 y sin '00'.");
        if (!Validaciones.ValidarProveedor(proveedor))
            return ResultadoOperacion.Falla("Proveedor inválido: 3 a 100 caracteres, solo letras (sin números).");
        string fechaNormalizada;
        if (!Validaciones.ValidarFecha(fecha, out fechaNormalizada))
            return ResultadoOperacion.Falla("Fecha inválida: use DD-MM-AAAA o AAAA-MM-DD, entre 01-01-1999 y hoy.");
        string observacionLimpia = observacion.Trim();
        if (observacionLimpia == "") observacionLimpia = "Sin observaciones";
        if (!Validaciones.ValidarObservacion(observacionLimpia))
            return ResultadoOperacion.Falla("Observación inválida: máximo 60 caracteres, sin números y mínimo 2 palabras.");
        string codigoLimpio = codigo.Trim().ToUpperInvariant();
        bool modificada = _repositorio.Actualizar(codigoLimpio, ruc.Trim(), proveedor.Trim(), fechaNormalizada, observacionLimpia);
        if (!modificada)
            return ResultadoOperacion.Falla("No existe una factura con el código " + codigoLimpio + ".");
        string aviso = Auditar(usuario, "MODIFICAR", "Factura " + codigoLimpio);
        return ResultadoOperacion.Ok("Factura " + codigoLimpio + " modificada correctamente." + aviso);
    }

    public ResultadoOperacion Eliminar(Usuario usuario, string codigo)
    {
        if (!Permisos.PuedeRealizar(usuario.Rol, AccionSistema.Eliminar))
            return ResultadoOperacion.Falla("Su rol no permite eliminar facturas.");
        string codigoLimpio = codigo.Trim().ToUpperInvariant();
        bool eliminada = _repositorio.EliminarPorCodigo(codigoLimpio);
        if (!eliminada)
            return ResultadoOperacion.Falla("No existe una factura con el código " + codigoLimpio + ".");
        string aviso = Auditar(usuario, "ELIMINAR", "Factura " + codigoLimpio);
        return ResultadoOperacion.Ok("Factura " + codigoLimpio + " eliminada." + aviso);
    }

    public ResultadoOperacion Exportar(Usuario usuario, int cantidad)
    {
        if (!Permisos.PuedeRealizar(usuario.Rol, AccionSistema.Exportar))
            return ResultadoOperacion.Falla("Su rol no permite exportar reportes.");
        List<Factura> facturas = _repositorio.ObtenerOrdenadasPorFecha(false);
        if (facturas.Count == 0)
            return ResultadoOperacion.Falla("No hay facturas para exportar.");
        if (cantidad > 0 && cantidad < facturas.Count)
        {
            facturas = facturas.GetRange(0, cantidad);
        }
        string ruta;
        try
        {
            ruta = ExportadorExcel.Exportar(facturas, usuario.NombreUsuario);
        }
        catch (Exception error)
        {
            return ResultadoOperacion.Falla("No se pudo generar el Excel: " + error.Message);
        }
        string aviso = Auditar(usuario, "EXPORTAR", facturas.Count + " registro(s) a Excel");
        ResultadoOperacion resultado = ResultadoOperacion.Ok("Reporte generado con " + facturas.Count + " registro(s)." + aviso);
        resultado.Dato = ruta;
        return resultado;
    }
}