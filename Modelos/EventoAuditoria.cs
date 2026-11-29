// ============================================================
// RRRosi.MesaDePartes - MODELOS
// Una fila del historial de cambios (auditoría).
// Autor: Zinedine Michael Callirgos Cabanillas
// ============================================================
namespace RRRosi.MesaDePartes;

public class EventoAuditoria
{
    public int Id { get; set; }
    public string Usuario { get; set; } = "";
    public string Accion { get; set; } = "";
    public string Detalle { get; set; } = "";
    public string FechaHora { get; set; } = ""; // AAAA-MM-DD HH:MM:SS (hora local)
}