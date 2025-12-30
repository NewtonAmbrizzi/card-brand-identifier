namespace CardBrandIdentifier.Services;

public sealed class LuhnValidator
{
    public bool IsValid(string digitsOnly)
    {
        if (string.IsNullOrWhiteSpace(digitsOnly))
            return false;

        if (!digitsOnly.All(char.IsDigit))
            return false;

        int sum = 0;
        bool doubleDigit = false;

        for (int i = digitsOnly.Length - 1; i >= 0; i--)
        {
            int d = digitsOnly[i] - '0';

            if (doubleDigit)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }

            sum += d;
            doubleDigit = !doubleDigit;
        }

        return (sum % 10) == 0;
    }
}
