// ============================================================
// RRRosi.MesaDePartes - MODELOS
// Resultado de una operación del sistema.
// Autor: Zinedine Michael Callirgos Cabanillas
// ============================================================

namespace RRRosi.MesaDePartes;

public class ResultadoOperacion
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = "";

    public static ResultadoOperacion Ok(string mensaje)
    {
        return new ResultadoOperacion
        {
            Exito = true,
            Mensaje = mensaje
        };
    }

    public static ResultadoOperacion Falla(string mensaje)
    {
        return new ResultadoOperacion
        {
            Exito = false,
            Mensaje = mensaje
        };
    }
}