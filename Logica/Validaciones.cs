// ============================================================
// VALIDACIONES (v1.2 web) - reglas pedidas por el profesor:
// RUC: 11 dígitos, prefijo 10/15/17/20 y SIN "00".
// Proveedor: 3 a 100 caracteres, solo letras.
// Observación: opcional; si se escribe, 5 a 60 caracteres,
// sin números y mínimo 2 palabras.
// Fecha: DD-MM-AAAA o AAAA-MM-DD, desde 1999 hasta HOY.
// Vacío = hoy.
// Autor: Zinedine Michael Callirgos Cabanillas
// ============================================================

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RRRosi.MesaDePartes;

public static class Validaciones
{
    public const int MaximoProveedor = 100;
    public const int MinimoNombreUsuario = 3;
    public const int MaximoNombreUsuario = 30;
    public const int MinimoClave = 15;
    public const int MaximoClave = 30;
    public const int MaximoObservacion = 60;
    public const int MinimoObservacion = 5;
    public const int AnioMinimo = 1999;

    public static bool ValidarRuc(string ruc)
    {
        string r = ruc.Trim();
        if (!Regex.IsMatch(r, @"\A[0-9]{11}\z")) return false;
        if (r.Contains("00")) return false;

        string prefijo = r.Substring(0, 2);
        return prefijo == "10" || prefijo == "15"
            || prefijo == "17" || prefijo == "20";
    }

    public static bool ValidarCodigoFactura(string codigo)
    {
        string c = codigo.Trim().ToUpperInvariant();
        return Regex.IsMatch(c, @"\AF[0-9]{3,}-[0-9]{4}\z");
    }

    public static bool ValidarProveedor(string proveedor)
    {
        string p = proveedor.Trim();
        if (p.Length < 3 || p.Length > MaximoProveedor) return false;

        return Regex.IsMatch(p, @"\A[a-zA-ZáéíóúÁÉÍÓÚñÑ\s&.\-']+\z");
    }

    public static bool ValidarObservacion(string observacion)
    {
        string o = observacion.Trim();

        if (o.Length == 0) return true;
        if (o.Length < MinimoObservacion || o.Length > MaximoObservacion) return false;
        if (Regex.IsMatch(o, @"[0-9]")) return false;

        if (!Regex.IsMatch(o, @"\A[a-zA-ZáéíóúÁÉÍÓÚñÑ\s.,;:!?()\-']+\z"))
            return false;

        string[] palabras = o.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return palabras.Length >= 2;
    }

    public static bool ValidarFecha(string fecha, out string normalizada)
    {
        normalizada = "";
        string f = fecha.Trim();

        if (f == "")
        {
            normalizada = DateTime.Now.ToString(
                "yyyy-MM-dd", CultureInfo.InvariantCulture);
            return true;
        }

        DateTime d;

        if (Regex.IsMatch(f, @"\A[0-9]{2}-[0-9]{2}-[0-9]{4}\z"))
        {
            if (!DateTime.TryParseExact(
                f, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out d))
                return false;
        }
        else if (Regex.IsMatch(f, @"\A[0-9]{4}-[0-9]{2}-[0-9]{2}\z"))
        {
            if (!DateTime.TryParseExact(
                f, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out d))
                return false;
        }
        else
        {
            return false;
        }

        if (d.Year < AnioMinimo) return false;
        if (d.Date > DateTime.Now.Date) return false;

        normalizada = d.ToString(
            "yyyy-MM-dd", CultureInfo.InvariantCulture);

        return true;
    }

    public static bool ValidarNombreUsuario(string nombre)
    {
        string n = nombre.Trim();

        if (n.Length < MinimoNombreUsuario ||
            n.Length > MaximoNombreUsuario)
            return false;

        return Regex.IsMatch(n, @"\A[a-zA-Z0-9_.]+\z");
    }

    public static bool ValidarClave(string clave)
    {
        if (clave == null) return false;

        if (clave.Length < MinimoClave ||
            clave.Length > MaximoClave)
            return false;

        bool tieneLetraODigito = false;

        foreach (char c in clave)
        {
            if (char.IsControl(c)) return false;

            if (char.IsLetterOrDigit(c))
                tieneLetraODigito = true;
        }

        return tieneLetraODigito;
    }
}