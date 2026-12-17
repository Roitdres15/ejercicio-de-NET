using System.Text.RegularExpressions;

namespace EjercicioM2NET1.Utils;

public static class TextoHelper
{
    // Quita espacios al inicio/final y reduce los espacios repetidos a uno solo
    public static string Normalizar(string? texto)
    {
        return string.IsNullOrWhiteSpace(texto)
            ? string.Empty
            : Regex.Replace(texto.Trim(), @"\s+", " ");
    }
    // true si tiene espacios al inicio, al final o dos espacios seguidos
    public static bool TieneEspaciosInvalidos(string? texto)
    {
        return !string.IsNullOrEmpty(texto) && texto != Normalizar(texto);
    }
}