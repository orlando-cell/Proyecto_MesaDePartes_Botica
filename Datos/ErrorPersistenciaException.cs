// ============================================================
// RRRosi.MesaDePartes - CAPA DE DATOS
// Excepción propia: las capas superiores atrapan esta clase y no
// necesitan conocer la librería SQLite.
// Autor: Juan Orlando Correa Flores
// ============================================================
using System;

namespace RRRosi.MesaDePartes;

public class ErrorPersistenciaException : Exception
{
    public ErrorPersistenciaException(string mensaje, Exception causa) : base(mensaje, causa)
    {
    }
}
