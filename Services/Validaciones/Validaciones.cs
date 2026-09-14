namespace NatacionApp.Services.Validaciones;

public static class Validaciones
{
    // Acepta de 3 a 4 palabras compuestas por letras en español (incluye tildes, ñ y diérisis).
    // Compatible al 100% tanto en servidor (C#) como en cliente (jQuery Unobtrusive / JS).
    public const string PatronNombreCompleto = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ]+(\s[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ]+){2,3}$";

    public const string PatronContractoEmergencia = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ]+(\s[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ]+){1,2}$";

    // Formato estándar de email
    public const string PatronEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    // Valida 8 dígitos exactos de Costa Rica, permitiendo opcionalmente un guion o espacio en el medio (ej. 88888888 o 8888-8888)
    public const string PatronTelefonoCR = @"^[24678]\d{3}[- ]?\d{4}$";
}