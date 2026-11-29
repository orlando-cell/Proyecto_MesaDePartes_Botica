,// ============================================================
// RRRosi.MesaDePartes - CAPA DE LÓGICA: AUDITORÍA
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