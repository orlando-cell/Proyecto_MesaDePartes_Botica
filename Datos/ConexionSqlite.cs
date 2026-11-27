// ============================================================
// RRRosi.MesaDePartes - CAPA DE DATOS
// Crea y abre conexiones a la base de datos y traduce los errores de SQLite
// a mensajes entendibles.
// Autor: Juan Orlando Correa Flores
// ============================================================
using Microsoft.Data.Sqlite;

namespace RRRosi.MesaDePartes;

public class ConexionSqlite
{
    private const int CodigoErrorRestriccion = 19;   // SQLITE_CONSTRAINT (UNIQUE, CHECK, NOT NULL)

    private readonly string _cadenaConexion;

    public string RutaBaseDatos { get; }

    public ConexionSqlite(string rutaBaseDatos)
    {
        RutaBaseDatos = rutaBaseDatos;

        // El constructor de cadenas escapa espacios y símbolos de la ruta
        SqliteConnectionStringBuilder constructor = new SqliteConnectionStringBuilder();
        constructor.DataSource = rutaBaseDatos;
        _cadenaConexion = constructor.ToString();
    }

    // Abre una conexión. Quien la reciba debe liberarla con "using".
    public SqliteConnection Abrir()
    {
        SqliteConnection conexion = new SqliteConnection(_cadenaConexion);
        try
        {
            conexion.Open();
        }
        catch
        {
            conexion.Dispose();
            throw;
        }
        return conexion;
    }

    // Convierte un error de SQLite en un mensaje para el usuario
    public static ErrorPersistenciaException Traducir(SqliteException error, string contexto)
    {
        string texto = error.Message;
        if (error.SqliteErrorCode == CodigoErrorRestriccion)
        {
            if (texto.Contains("CHECK"))
            {
                return new ErrorPersistenciaException(
                    contexto + ": los datos no cumplen las reglas de la base de datos " +
                    "(RUC de 11 dígitos, fecha real, proveedor no vacío).", error);
            }
            if (texto.Contains("UNIQUE"))
            {
                return new ErrorPersistenciaException(
                    contexto + ": ya existe un registro con ese valor único.", error);
            }
        }
        return new ErrorPersistenciaException(contexto + ": " + texto, error);
    }
}
