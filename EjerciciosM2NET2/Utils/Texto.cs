using System.Text.RegularExpressions;

namespace EjercicioM2NET1.Utils;

public static class TextoHelper
{
    
    public static string Normalizar(string? texto)
    {
        return string.IsNullOrWhiteSpace(texto)
            ? string.Empty
            : Regex.Replace(texto.Trim(), @"\s+", " ");
    }
    
    public static bool TieneEspaciosInvalidos(string? texto)
    {
        return !string.IsNullOrEmpty(texto) && texto != Normalizar(texto);
    }
}