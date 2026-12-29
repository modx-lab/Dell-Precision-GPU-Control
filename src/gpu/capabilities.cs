sealed class Capabilities
{
    // Поддержка известна только после реальной команды
    public bool? Core, Memory;
    public string Source = "—";
    public static string Status(bool? value)
    {
        return !value.HasValue ? "Unknown" : value.Value ? "Supported" : "Unsupported";
    }
}
