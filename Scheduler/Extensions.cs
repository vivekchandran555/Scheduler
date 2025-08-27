namespace Scheduler;

public static class Extensions
{
    public static TEnum ParseEnum<TEnum>(string value, bool ignoreCase = true) where TEnum : struct, Enum
    {
        if (Enum.TryParse<TEnum>(value, ignoreCase, out var result))
            return result;

        return default;
    }

    public static TEnum? ParseEnumOrNull<TEnum>(string? value, bool ignoreCase = true) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (Enum.TryParse<TEnum>(value, ignoreCase, out var result))
            return result;

        return null;
    }
}