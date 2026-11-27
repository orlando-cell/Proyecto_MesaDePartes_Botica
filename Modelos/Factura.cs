// ============================================================
// RRRosi.MesaDePartes - MODELOS
// Factura: comprobante de un proveedor.
// Autor: Juan Orlando Correa Flores
// ============================================================
namespace RRRosi.MesaDePartes;

public class Factura
{
    // Clave interna que asigna SQLite (AUTOINCREMENT). Nunca se repite.
    public int Id { get; set; }

    // Código visible (F001-0001). Lo calcula la base de datos a partir del Id:
    // el usuario NUNCA lo escribe al registrar.
    public string Codigo { get; set; } = "";

    public string Ruc { get; set; } = "";
    public string Proveedor { get; set; } = "";
    public string Fecha { get; set; } = "";          // formato AAAA-MM-DD
    public string Observacion { get; set; } = "";

    // Constructor vacío: lo usa el lector de la base de datos
    public Factura()
    {
    }

    // Constructor para una factura nueva (sin Id ni Código: los asigna la base de datos)
    public Factura(string ruc, string proveedor, string fecha, string observacion)
    {
        Ruc = ruc;
        Proveedor = proveedor;
        Fecha = fecha;
        Observacion = observacion;
    }
}
