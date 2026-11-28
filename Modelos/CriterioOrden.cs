// ============================================================
// RRRosi.MesaDePartes - MODELOS
// Criterios de ordenamiento disponibles en la opción 4.
//  - Las fechas las ordena SQLite (ORDER BY).
//  - El proveedor lo ordena C# con el algoritmo Selection Sort.
// Autor: Cristian Omar Huaman Rojas
// ============================================================
namespace RRRosi.MesaDePartes;

public enum CriterioOrden
{
    FechaAscendente,
    FechaDescendente,
    ProveedorAscendente,
    ProveedorDescendente
}