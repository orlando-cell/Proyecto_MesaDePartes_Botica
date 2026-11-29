// ============================================================
// CONTROL DE ACCESO POR ROL (v1.2 web)
// Acción                SuperAdmin  Admin  Registrador
// Todo                       Sí       Sí       No
// Gestionar usuarios         Sí       No       No
// Eliminar / Ver auditoría   Sí       Sí       No
// Modificar                  Sí       Sí       No
// Registrar/Buscar/Ordenar/
// Listar/Exportar            Sí       Sí       Sí
// Autor: Zinedine Michael Callirgos Cabanillas
// ============================================================

namespace RRRosi.MesaDePartes;

public static class Permisos
{
    public static bool PuedeRealizar(RolUsuario rol, AccionSistema accion)
    {
        switch (rol)
        {
            case RolUsuario.SuperAdministrador:
                return true;

            case RolUsuario.Administrador:
                return accion != AccionSistema.GestionarUsuarios;

            case RolUsuario.Registrador:
                return accion == AccionSistema.Registrar
                    || accion == AccionSistema.Buscar
                    || accion == AccionSistema.Ordenar
                    || accion == AccionSistema.Listar
                    || accion == AccionSistema.Exportar;

            default:
                return false;
        }
    }
}