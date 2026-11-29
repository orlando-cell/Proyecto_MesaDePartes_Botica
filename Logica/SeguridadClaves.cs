// ============================================================
// RRRosi.MesaDePartes - CAPA DE LÓGICA: SEGURIDAD DE CONTRASEÑAS
// Las contraseñas NO se guardan: se guarda su HASH.
//  - PBKDF2 con SHA-256 y 100 000 iteraciones: calcular un hash es lento a propósito,
//    para que probar millones de claves sea costoso.
//  - Cada usuario tiene su propia SAL aleatoria: dos usuarios con la misma clave
//    tienen hashes distintos.
//  - La comparación es de tiempo constante (FixedTimeEquals).
// Es una protección de nivel de aplicación: el archivo .db no está cifrado.
// Autor: Zinedine Michael Callirgos Cabanillas
// ============================================================
using System;
using System.Security.Cryptography;

namespace RRRosi.MesaDePartes;

public static class SeguridadClaves
{
    private const int Iteraciones = 100000;
    private const int BytesSal = 16;
    private const int BytesHash = 32;

    public static string GenerarSal()
    {
        byte[] sal = RandomNumberGenerator.GetBytes(BytesSal);
        return Convert.ToBase64String(sal);
    }

    public static string CalcularHash(string clave, string salBase64)
    {
        byte[] sal = Convert.FromBase64String(salBase64);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, BytesHash);
        return Convert.ToBase64String(hash);
    }

    public static bool Verificar(string clave, string salBase64, string hashEsperadoBase64)
    {
        byte[] calculado = Convert.FromBase64String(CalcularHash(clave, salBase64));
        byte[] esperado = Convert.FromBase64String(hashEsperadoBase64);
        return CryptographicOperations.FixedTimeEquals(calculado, esperado);
    }
}
