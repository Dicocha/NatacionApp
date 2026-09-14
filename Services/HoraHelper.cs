namespace NatacionApp.Services;

public static class HoraHelper
{
    public static string A12Horas(this TimeSpan hora)
    {
        return DateTime.Today.Add(hora).ToString("hh:mm tt");
    }
}