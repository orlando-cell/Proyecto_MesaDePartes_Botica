// ============================================================
// RRRosi.MesaDePartes - CAPA DE LÓGICA: AUDITORÍA (historial de cambios)
// Registra QUIÉN hizo QUÉ y CUÁNDO. En el detalle solo va el código de la factura:
// nunca RUC, proveedores ni contraseñas.
// Es un registro de buenas prácticas del prototipo, no una prueba legal.
// Autor: Zinedine Michael Callirgos Cabanillas
// ============================================================
using System.Collections.Generic;

namespace RRRosi.MesaDePartes;

public class ServicioAuditoria
{
    private const int MaximoDetalle = 150;
    private const int CantidadPorDefecto = 30;
    private const int CantidadMaxima = 500;

    private readonly RepositorioAuditoria _repositorio;

    public ServicioAuditoria(RepositorioAuditoria repositorio)
    {
        _repositorio = repositorio;
    }

    // Guarda el evento. Si no se pudo guardar retorna false (no interrumpe la operación
    // ya realizada; quien llama puede avisar al usuario).
    public bool IntentarRegistrar(string usuario, string accion, string detalle)
    {
        if (detalle.Length > MaximoDetalle)
        {
            detalle = detalle.Substring(0, MaximoDetalle);
        }
        try
        {
            _repositorio.Registrar(usuario, accion, detalle);
            return true;
        }
        catch (ErrorPersistenciaException)
        {
            return false;
        }
    }

    // Solo el Administrador puede consultar el historial; para otros roles retorna null.
    public List<EventoAuditoria> ObtenerUltimos(Usuario usuario, int cantidad)
    {
        if (!Permisos.PuedeRealizar(usuario.Rol, AccionSistema.VerAuditoria))
        {
            return null;
        }
        if (cantidad < 1)
        {
            cantidad = CantidadPorDefecto;
        }
        if (cantidad > CantidadMaxima)
        {
            cantidad = CantidadMaxima;
        }
        return _repositorio.ObtenerUltimos(cantidad);
    }
}
