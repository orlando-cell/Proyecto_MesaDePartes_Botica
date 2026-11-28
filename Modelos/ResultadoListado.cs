// ============================================================
// RRRosi.MesaDePartes - MODELOS
// Resultado de listar/ordenar: las facturas y cómo se obtuvieron
// (método, consulta SQL si corresponde y tiempo), para explicarlo en pantalla.
// Autor: Cristian Omar Huaman Rojas
// ============================================================
using System.Collections.Generic;

namespace RRRosi.MesaDePartes;

public class ResultadoListado
{
    public List<Factura> Facturas { get; set; } = new List<Factura>();
    public string Metodo { get; set; } = "";
    public string ConsultaSql { get; set; } = "";     // vacío si se ordenó en C#
    public double Milisegundos { get; set; }
}