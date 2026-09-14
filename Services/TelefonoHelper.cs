namespace NatacionApp.Services;

public static class TelefonoHelper
{
    public static string? NormalizarTelefono(string? telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono)) return telefono;

        var digitos = new string(telefono.Where(char.IsDigit).ToArray());
        if (digitos.Length <= 8) return digitos;

        return digitos[..8];
    }

    public static string FormatearTelefonoCR(string? telefono)
    {
        var digitos = NormalizarTelefono(telefono);
        if (string.IsNullOrEmpty(digitos)) return string.Empty;
        if (digitos.Length == 8) return digitos[..4] + "-" + digitos[4..];
        return digitos;
    }
}