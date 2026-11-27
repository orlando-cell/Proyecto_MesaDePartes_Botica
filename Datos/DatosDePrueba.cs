// ============================================================
// RRRosi.MesaDePartes - CAPA DE DATOS: DATOS DE PRUEBA (SIMULADOS)
// 60 facturas iniciales generadas con una regla fija (siempre los mismos datos).
// Razones sociales y RUC son INVENTADOS: la farmacia no entregó datos reales.
// Los RUC cumplen las reglas v1.2: 11 dígitos, prefijo 10/15/17/20 y sin "00".
// MODO DEMOSTRACIÓN: ocupan los id 9939 a 9998 (F001-9939 ... F001-9998).
// Autor: Juan Orlando Correa Flores
// ============================================================
using System.Collections.Generic;
namespace RRRosi.MesaDePartes;
public static class DatosDePrueba
{
    private static readonly bool ModoDemostracion = true;
    private const int IdInicialDemostracion = 9939;
    private static readonly string[] Proveedores =
    {
        "Lab. Andinos del Perú SAC",
        "Distribuidora Farma Norte SA",
        "Droguería San Martín EIRL",
        "Medicamentos del Pacífico",
        "Importadora Salud Total SAC",
        "Laboratorio Nova Pharma SA",
        "Farmacéutica Los Andes SRL",
        "Droguería Perú Salud SAC",
        "Corporación Médica Inca SAC",
        "Genéricos Peruanos SAC",
        "Botica Express Distribuidora",
        "Laboratorios Ñandú Pharma"
    };
    // Un RUC válido por proveedor: 11 dígitos, prefijo 10/15/17/20 y sin "00" en ninguna parte.
    private static readonly string[] Rucs =
    {
        "20123456789",
        "10987654321",
        "15234567891",
        "17345678912",
        "20456789123",
        "10567891234",
        "15678912345",
        "17789123456",
        "20891234567",
        "10912345678",
        "15123456789",
        "17123456781"
    };
    private static readonly string[] Observaciones =
    {
        "Lote de Paracetamol recibido",
        "Antibióticos en revisión",
        "Sin observaciones",
        "Pendiente de pago",
        "Cajas con embalaje dañado",
        "Productos refrigerados OK",
        "Falta guía de remisión",
        "Lote de analgésicos conforme",
        "Vitaminas y suplementos",
        "Devolución parcial acordada"
    };
    private static readonly string[] Fechas =
    {
        "2025-03-14", "2024-11-02", "2026-01-20", "2024-05-30", "2025-08-08",
        "2026-04-17", "2024-02-12", "2025-12-01", "2024-09-25", "2026-06-05",
        "2025-01-31", "2024-07-19", "2026-09-10", "2025-05-22", "2024-03-03",
        "2026-02-27", "2025-10-15", "2024-12-18", "2026-07-08", "2025-04-09",
        "2024-08-14", "2026-03-11", "2025-06-30", "2024-01-23", "2026-10-02",
        "2025-09-17", "2024-10-07", "2026-05-14", "2025-02-28", "2024-06-21",
        "2025-11-26", "2026-08-19", "2024-04-16", "2025-07-03", "2026-01-06",
        "2024-11-29", "2025-03-14", "2026-06-05", "2024-02-29", "2025-12-24",
        "2026-09-30", "2024-05-08", "2025-08-25", "2026-03-03", "2024-09-11",
        "2025-01-13", "2026-10-20", "2024-12-05", "2025-05-06", "2026-07-27",
        "2024-03-19", "2025-10-31", "2026-02-10", "2024-07-02", "2025-04-21",
        "2026-04-30", "2024-08-28", "2025-06-12", "2026-11-03", "2024-10-24"
    };
    public static int ObtenerIdInicial()
    {
        if (ModoDemostracion)
        {
            return IdInicialDemostracion;
        }
        return 1;
    }
    public static List<Factura> Generar()
    {
        List<Factura> lista = new List<Factura>();
        int idInicial = ObtenerIdInicial();
        for (int i = 0; i < Fechas.Length; i++)
        {
            int indiceProveedor = (i * 5) % Proveedores.Length;
            int indiceObservacion = (i * 3) % Observaciones.Length;
            Factura factura = new Factura();
            factura.Id = idInicial + i;
            factura.Ruc = Rucs[indiceProveedor];   // RUC válido según las reglas v1.2
            factura.Proveedor = Proveedores[indiceProveedor];
            factura.Fecha = Fechas[i];
            factura.Observacion = Observaciones[indiceObservacion];
            lista.Add(factura);
        }
        return lista;
    }
}