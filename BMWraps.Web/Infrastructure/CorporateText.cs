namespace BMWraps.Web.Infrastructure;

public static class CorporateText
{
    public static IReadOnlyList<string> Paragraphs(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return [];

        return value
            .Replace("\r\n", "\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
