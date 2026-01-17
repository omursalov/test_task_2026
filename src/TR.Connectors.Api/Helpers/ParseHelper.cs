namespace TR.Connectors.Api.Helpers
{
    public static class ParseHelper
    {
        public static bool StringToBool(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
        }

        public static string BoolToString(bool value)
        {
            return value.ToString().ToLower();
        }
    }
}