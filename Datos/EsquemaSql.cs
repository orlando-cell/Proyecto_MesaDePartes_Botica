// ============================================================
// ESQUEMA SQL (v1.2 web): las reglas también viven en la base (2.ª línea de defensa).
//  RUC: 11 dígitos, prefijo válido y sin '00'.
//  Proveedor: 3-100 caracteres y sin dígitos.
//  Observación: máx. 60 y sin dígitos.
//  Fecha: real y >= 1999-01-01.
//  Roles: SUPERADMINISTRADOR / ADMINISTRADOR / REGISTRADOR.
// Autor: Juan Orlando Correa Flores
// ============================================================
namespace RRRosi.MesaDePartes;
public static class EsquemaSql
{
    public const string FormulaCodigo =
        "'F' || printf('%03d', ({0} - 1) / 9999 + 1) || '-' || printf('%04d', ({0} - 1) % 9999 + 1)";

    public static readonly string[] Instrucciones =
    {
        "CREATE TABLE IF NOT EXISTS facturas (" +
        "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
        "codigo TEXT GENERATED ALWAYS AS (" +
            "'F' || printf('%03d', (id - 1) / 9999 + 1) || '-' || printf('%04d', (id - 1) % 9999 + 1)" +
        ") VIRTUAL, " +
        "ruc TEXT NOT NULL CHECK (length(ruc) = 11 AND ruc NOT GLOB '*[^0-9]*' " +
            "AND ruc NOT LIKE '%00%' AND substr(ruc,1,2) IN ('10','15','17','20')), " +
        "proveedor TEXT NOT NULL CHECK (length(trim(proveedor)) BETWEEN 3 AND 100 " +
            "AND proveedor NOT GLOB '*[0-9]*'), " +
        "fecha TEXT NOT NULL DEFAULT (date('now','localtime')) " +
            "CHECK (date(fecha) IS NOT NULL AND date(fecha) = fecha AND fecha >= '1999-01-01'), " +
        "observacion TEXT NOT NULL DEFAULT 'Sin observaciones' " +
            "CHECK (length(observacion) <= 60 AND observacion NOT GLOB '*[0-9]*'))",
        "CREATE UNIQUE INDEX IF NOT EXISTS ux_facturas_codigo ON facturas (codigo)",
        "CREATE INDEX IF NOT EXISTS ix_facturas_fecha ON facturas (fecha)",
        "CREATE INDEX IF NOT EXISTS ix_facturas_ruc ON facturas (ruc)",
        "CREATE TABLE IF NOT EXISTS usuarios (" +
        "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
        "usuario TEXT NOT NULL UNIQUE COLLATE NOCASE CHECK (length(usuario) BETWEEN 3 AND 30), " +
        "clave_hash TEXT NOT NULL, " +
        "clave_sal TEXT NOT NULL, " +
        "rol TEXT NOT NULL CHECK (rol IN ('SUPERADMINISTRADOR','ADMINISTRADOR','REGISTRADOR')))",
        "CREATE TABLE IF NOT EXISTS auditoria (" +
        "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
        "usuario TEXT NOT NULL, " +
        "accion TEXT NOT NULL, " +
        "detalle TEXT NOT NULL DEFAULT '', " +
        "fecha_hora TEXT NOT NULL DEFAULT (datetime('now','localtime')))"
    };
}