// ============================================================
// RRRosi.MesaDePartes - MODELOS
// Usuario del sistema. La contraseña NUNCA se guarda en texto:
// solo su hash (PBKDF2) y la sal usada para calcularlo.
// Autor: Zinedine Michael Callirgos Cabanillas
// ============================================================
namespace RRRosi.MesaDePartes;

public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string ClaveHash { get; set; } = "";
    public string ClaveSal { get; set; } = "";
    public RolUsuario Rol { get; set; }
}

{}