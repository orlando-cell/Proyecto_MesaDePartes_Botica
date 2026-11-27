// ============================================================
// RRRosi.MesaDePartes - CAPA DE DATOS
// Ubicación de la base de datos y de los reportes.
// Se guardan en la CARPETA DEL PROYECTO (donde está el .csproj), a la vista en el
// explorador de VS Code / Visual Studio:
//     BaseDeDatos\farmacia_rr_rosi.db
//     Reportes\Facturas_Farmacia_RR_Rosi_AAAAMMDD_HHMMSS.xlsx
// Si el programa se copia a otro equipo o a un USB (sin .csproj), usa la carpeta
// del programa.
// Autor: Juan Orlando Correa Flores
// ============================================================
using System;
using System.IO;

namespace RRRosi.MesaDePartes;

public static class RutasProyecto
{
    private const string NombreBaseDatos = "farmacia_rr_rosi.db";
    private const string CarpetaBaseDatos = "BaseDeDatos";
    private const string CarpetaReportes = "Reportes";

    // Sube desde bin\Debug\net10.0 hasta encontrar el .csproj.
    public static string ObtenerCarpetaRaiz()
    {
        DirectoryInfo carpeta = new DirectoryInfo(AppContext.BaseDirectory);
        while (carpeta != null)
        {
            if (carpeta.GetFiles("*.csproj").Length > 0)
            {
                return carpeta.FullName;
            }
            carpeta = carpeta.Parent;
        }
        return AppContext.BaseDirectory;
    }

    public static string ObtenerRutaBaseDatos()
    {
        string carpeta = Path.Combine(ObtenerCarpetaRaiz(), CarpetaBaseDatos);
        Directory.CreateDirectory(carpeta);
        return Path.Combine(carpeta, NombreBaseDatos);
    }

    public static string ObtenerCarpetaReportes()
    {
        string carpeta = Path.Combine(ObtenerCarpetaRaiz(), CarpetaReportes);
        Directory.CreateDirectory(carpeta);
        return carpeta;
    }
}
