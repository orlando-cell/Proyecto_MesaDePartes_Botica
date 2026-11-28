// ============================================================
// RRRosi.MesaDePartes - MODELOS
// Resultado de una operación de la capa lógica: éxito o falla con un mensaje
// para mostrar al usuario. Evita usar excepciones para errores esperados
// (por ejemplo, "RUC inválido").
// Autor: Alvaro Leandro Gutierrez Carranza
// ============================================================
namespace RRRosi.MesaDePartes;

public class ResultadoOperacion
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = "";

    // Dato opcional que acompaña al resultado (por ejemplo, la ruta del Excel generado)
    public string Dato { get; set; } = "";

    public static ResultadoOperacion Ok(string mensaje)
    {
        ResultadoOperacion resultado = new ResultadoOperacion();
        resultado.Exito = true;
        resultado.Mensaje = mensaje;
        return resultado;
    }

    public static ResultadoOperacion Falla(string mensaje)
    {
        ResultadoOperacion resultado = new ResultadoOperacion();
        resultado.Exito = false;
        resultado.Mensaje = mensaje;
        return resultado;
    }
}