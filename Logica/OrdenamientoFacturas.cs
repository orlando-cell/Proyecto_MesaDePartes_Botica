// ============================================================
// ORDENAMIENTO (v1.2 web): Merge Sort por proveedor en C# (O(n log n), estable).
// Las fechas las sigue ordenando SQLite con ORDER BY.
// Se conserva Selection Sort solo para comparar tiempos en la demostración.
// Autor: Cristian Omar Huaman Rojas
// ============================================================
using System.Collections.Generic;
using System.Globalization;
namespace RRRosi.MesaDePartes;

public static class OrdenamientoFacturas
{
    public static List<Factura> OrdenarPorProveedorMerge(List<Factura> facturas, bool ascendente)
    {
        List<Factura> copia = new List<Factura>(facturas);
        return MergeSort(copia, ascendente);
    }

    private static List<Factura> MergeSort(List<Factura> lista, bool ascendente)
    {
        if (lista.Count <= 1) return lista;
        int medio = lista.Count / 2;
        List<Factura> izquierda = new List<Factura>(medio);
        List<Factura> derecha = new List<Factura>(lista.Count - medio);
        for (int i = 0; i < lista.Count; i++)
        {
            if (i < medio) izquierda.Add(lista[i]); else derecha.Add(lista[i]);
        }
        return Mezclar(MergeSort(izquierda, ascendente), MergeSort(derecha, ascendente), ascendente);
    }

    private static List<Factura> Mezclar(List<Factura> izquierda, List<Factura> derecha, bool ascendente)
    {
        List<Factura> resultado = new List<Factura>(izquierda.Count + derecha.Count);
        int i = 0, j = 0;
        while (i < izquierda.Count && j < derecha.Count)
        {
            if (DebeIrAntes(izquierda[i], derecha[j], ascendente)) { resultado.Add(izquierda[i]); i++; }
            else { resultado.Add(derecha[j]); j++; }
        }
        while (i < izquierda.Count) { resultado.Add(izquierda[i]); i++; }
        while (j < derecha.Count) { resultado.Add(derecha[j]); j++; }
        return resultado;
    }

    // Selection Sort (se conserva para comparar O(n^2) vs O(n log n) en la sustentación)
    public static List<Factura> OrdenarPorProveedorSeleccion(List<Factura> facturas, bool ascendente)
    {
        List<Factura> copia = new List<Factura>(facturas);
        int n = copia.Count;
        for (int i = 0; i < n - 1; i++)
        {
            int indicePrimero = i;
            for (int j = i + 1; j < n; j++)
            {
                if (DebeIrAntes(copia[j], copia[indicePrimero], ascendente)) indicePrimero = j;
            }
            Factura temporal = copia[i];
            copia[i] = copia[indicePrimero];
            copia[indicePrimero] = temporal;
        }
        return copia;
    }

    private static bool DebeIrAntes(Factura a, Factura b, bool ascendente)
    {
        int comparacion = string.Compare(a.Proveedor, b.Proveedor, CultureInfo.InvariantCulture, CompareOptions.IgnoreCase);
        if (!ascendente) comparacion = -comparacion;
        if (comparacion == 0) return a.Id < b.Id;
        return comparacion < 0;
    }
}