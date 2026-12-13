namespace BMWraps.Business;

public static class WhatsAppLink
{
    public const string DefaultButtonText = "WhatsApp'tan Yaz";
    public const string PositionLeft = "left";
    public const string PositionRight = "right";

    /// <summary>
    /// Keeps digits only. A Turkish mobile written as 05xx becomes 905xx.
    /// </summary>
    public static bool TryNormalizePhone(string? input, out string digits)
    {
        digits = string.Empty;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var raw = new string(input.Where(char.IsDigit).ToArray());
        if (raw.Length == 0)
            return false;

        if (raw.StartsWith("00", StringComparison.Ordinal))
            raw = raw[2..];

        if (raw.Length == 11 && raw[0] == '0')
            raw = "90" + raw[1..];
        else if (raw.Length == 10 && raw[0] == '5')
            raw = "90" + raw;

        raw = raw.TrimStart('0');
        if (raw.Length is < 8 or > 15)
            return false;

        digits = raw;
        return true;
    }

    public static string NormalizePosition(string? position) =>
        string.Equals(position, PositionLeft, StringComparison.OrdinalIgnoreCase)
            ? PositionLeft
            : PositionRight;

    public static string? BuildWebUrl(string? phone, string? message)
    {
        if (!TryNormalizePhone(phone, out var digits))
            return null;

        var url = "https://web.whatsapp.com/send?phone=" + digits;
        if (!string.IsNullOrWhiteSpace(message))
            url += "&text=" + Uri.EscapeDataString(message.Trim());
        return url;
    }
}
