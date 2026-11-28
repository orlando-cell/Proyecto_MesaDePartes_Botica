// ============================================================
// RRRosi.MesaDePartes - CAPA DE LÓGICA: BÚSQUEDA POR PROVEEDOR (en C#)
// La búsqueda por código la hace SQLite (WHERE codigo = @codigo, con índice).
// La búsqueda por proveedor se hace aquí, en C#, porque el LIKE de SQLite solo ignora
// mayúsculas en letras ASCII: 'Ñandú' LIKE 'ñandú' da falso. En C# se ignoran mayúsculas
// Y tildes, así "drogueria" encuentra "Droguería" y "nandu" encuentra "Ñandú".
// Autor: Alvaro Leandro Gutierrez Carranza
// ============================================================
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace RRRosi.MesaDePartes;

public static class BusquedaFacturas
{
    // Búsqueda PARCIAL secuencial: revisa las facturas de inicio a fin y se queda con las
    // que contienen el texto buscado. Complejidad O(n * m).
    public static List<Factura> BuscarPorProveedor(List<Factura> facturas, string nombreProveedor)
    {
        string textoBuscado = QuitarTildes(nombreProveedor.Trim());
        List<Factura> resultados = new List<Factura>();

        foreach (Factura factura in facturas)
        {
            string proveedor = QuitarTildes(factura.Proveedor);
            if (proveedor.Contains(textoBuscado, StringComparison.OrdinalIgnoreCase))
            {
                resultados.Add(factura);
            }
        }
        return resultados;
    }

    // Quita las tildes: "Droguería" -> "Drogueria", "Ñandú" -> "Nandu".
    // Normalize(FormD) separa cada letra de su tilde; luego se descartan las tildes sueltas.
    private static string QuitarTildes(string texto)
    {
        string descompuesto = texto.Normalize(NormalizationForm.FormD);
        StringBuilder resultado = new StringBuilder();
        foreach (char letra in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(letra) != UnicodeCategory.NonSpacingMark)
            {
                resultado.Append(letra);
            }
        }
        return resultado.ToString().Normalize(NormalizationForm.FormC);
    }
}