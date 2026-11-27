// ============================================================
// RRRosi.MesaDePartes - CAPA DE DATOS: REPORTE EN EXCEL (.xlsx)
// Se eligió Excel porque es la herramienta con la que trabaja la farmacia.
// Cada exportación crea un archivo NUEVO con la fecha y hora en el nombre,
// dentro de la carpeta Reportes del proyecto. Usa la librería ClosedXML.
// Autor: Juan Orlando Correa Flores
// ============================================================
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ClosedXML.Excel;

namespace RRRosi.MesaDePartes;

public static class ExportadorExcel
{
    private const int FilaEncabezado = 4;     // filas 1 y 2: título; fila 3: espacio
    private const int TotalColumnas = 5;
    private const string ColorInstitucional = "#1F4E78";

    // Crea el .xlsx y retorna su ruta completa. Puede lanzar excepciones de archivo
    // (carpeta sin permisos, disco lleno, etc.); quien la llame debe manejarlas.
    public static string Exportar(List<Factura> facturas, string usuario)
    {
        if (facturas == null || facturas.Count == 0)
        {
            throw new InvalidOperationException("No hay facturas para exportar.");
        }

        string carpeta = RutasProyecto.ObtenerCarpetaReportes();
        string marcaTiempo = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
        string ruta = Path.GetFullPath(
            Path.Combine(carpeta, "Facturas_Farmacia_RR_Rosi_" + marcaTiempo + ".xlsx"));

        using (XLWorkbook libro = new XLWorkbook())
        {
            IXLWorksheet hoja = libro.Worksheets.Add("Facturas");

            // 1) Encabezados de la tabla
            string[] encabezados = { "Código", "RUC", "Proveedor", "Fecha", "Observación" };
            for (int columna = 0; columna < encabezados.Length; columna++)
            {
                hoja.Cell(FilaEncabezado, columna + 1).Value = encabezados[columna];
            }

            // 2) Una fila por factura
            for (int i = 0; i < facturas.Count; i++)
            {
                int fila = FilaEncabezado + 1 + i;
                hoja.Cell(fila, 1).Value = facturas[i].Codigo;
                hoja.Cell(fila, 2).Value = facturas[i].Ruc;
                hoja.Cell(fila, 3).Value = facturas[i].Proveedor;
                hoja.Cell(fila, 4).Value = facturas[i].Fecha;
                hoja.Cell(fila, 5).Value = facturas[i].Observacion;
            }
            int filaFinal = FilaEncabezado + facturas.Count;

            // 3) Tabla de Excel con filtros automáticos activos
            IXLRange rangoTabla = hoja.Range(FilaEncabezado, 1, filaFinal, TotalColumnas);
            IXLTable tabla = rangoTabla.CreateTable();
            tabla.Theme = XLTableTheme.TableStyleMedium2;
            tabla.ShowAutoFilter = true;

            // 4) Encabezados: fondo azul institucional, texto blanco en negrita
            IXLRange cabecera = hoja.Range(FilaEncabezado, 1, FilaEncabezado, TotalColumnas);
            cabecera.Style.Font.Bold = true;
            cabecera.Style.Font.FontColor = XLColor.White;
            cabecera.Style.Fill.BackgroundColor = XLColor.FromHtml(ColorInstitucional);

            // 5) Ajustar el ancho de las columnas al contenido.
            //    Se hace ANTES de escribir el título para que su texto largo no ensanche la columna A.
            hoja.Columns().AdjustToContents();

            // 6) Título institucional (celdas combinadas de A a E)
            IXLRange titulo = hoja.Range(1, 1, 1, TotalColumnas);
            titulo.Merge();
            hoja.Cell(1, 1).Value = "FARMACIA R&R ROSI - REPORTE GENERAL DE FACTURAS DE PROVEEDORES";
            titulo.Style.Font.Bold = true;
            titulo.Style.Font.FontSize = 14;
            titulo.Style.Font.FontColor = XLColor.White;
            titulo.Style.Fill.BackgroundColor = XLColor.FromHtml(ColorInstitucional);
            titulo.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            IXLRange subtitulo = hoja.Range(2, 1, 2, TotalColumnas);
            subtitulo.Merge();
            hoja.Cell(2, 1).Value = "Tu salud, nuestra prioridad  |  Generado: " +
                DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                "  |  Por: " + usuario + "  |  Registros: " + facturas.Count;
            subtitulo.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            libro.SaveAs(ruta);
        }
        return ruta;
    }
}
