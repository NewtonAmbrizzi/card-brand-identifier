namespace CardBrandIdentifier.Services;

public sealed class InputNormalizer
{
    public string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Mantém apenas dígitos
        var digits = new string(input.Where(char.IsDigit).ToArray());
        return digits;
    }
}
