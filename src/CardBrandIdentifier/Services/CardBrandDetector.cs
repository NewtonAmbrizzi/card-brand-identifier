using CardBrandIdentifier.Models;

namespace CardBrandIdentifier.Services;

public sealed class CardBrandDetector
{
    private readonly InputNormalizer _normalizer;
    private readonly LuhnValidator _luhn;

    public CardBrandDetector(InputNormalizer normalizer, LuhnValidator luhn)
    {
        _normalizer = normalizer;
        _luhn = luhn;
    }

    public CardBrandResult Detect(string rawInput, bool validateWithLuhn = true)
    {
        var normalized = _normalizer.Normalize(rawInput);

        if (string.IsNullOrEmpty(normalized))
            return new CardBrandResult(false, "Entrada vazia.", normalized, CardBrand.Unknown);

        // Tamanhos típicos
        // Visa: 13/16/19
        // MasterCard: 16
        // Amex: 15
        // Discover: 16/19
        // Diners: 14
        // JCB: 16-19
        if (normalized.Length < 13 || normalized.Length > 19)
            return new CardBrandResult(false, "Tamanho do número fora do intervalo esperado (13 a 19).", normalized, CardBrand.Unknown);

        if (validateWithLuhn && !_luhn.IsValid(normalized))
            return new CardBrandResult(false, "Falhou na validação de Luhn.", normalized, CardBrand.Unknown);

        var brand = DetectBrandByRules(normalized);
        if (brand == CardBrand.Unknown)
            return new CardBrandResult(true, "Bandeira não identificada (Unknown).", normalized, CardBrand.Unknown);

        return new CardBrandResult(true, "OK", normalized, brand);
    }

    private static CardBrand DetectBrandByRules(string n)
    {
        int len = n.Length;

        // VISA: começa com 4 e tem 13/16/19
        if (n.StartsWith("4") && (len == 13 || len == 16 || len == 19))
            return CardBrand.Visa;

        // AMEX: 34 ou 37 e 15 dígitos
        if (len == 15 && (n.StartsWith("34") || n.StartsWith("37")))
            return CardBrand.AmericanExpress;

        // MASTERCARD: 51-55 ou 2221-2720 e 16 dígitos
        if (len == 16)
        {
            int prefix2 = int.Parse(n.Substring(0, 2));
            if (prefix2 >= 51 && prefix2 <= 55)
                return CardBrand.MasterCard;

            int prefix4 = int.Parse(n.Substring(0, 4));
            if (prefix4 >= 2221 && prefix4 <= 2720)
                return CardBrand.MasterCard;
        }

        // DISCOVER: 6011, 65, 644-649 (típico 16 ou 19)
        if (len == 16 || len == 19)
        {
            if (n.StartsWith("6011") || n.StartsWith("65"))
                return CardBrand.Discover;

            int prefix3 = int.Parse(n.Substring(0, 3));
            if (prefix3 >= 644 && prefix3 <= 649)
                return CardBrand.Discover;
        }

        // DINERS CLUB: 300-305, 36, 38 e 14 dígitos
        if (len == 14)
        {
            int prefix3 = int.Parse(n.Substring(0, 3));
            if (prefix3 >= 300 && prefix3 <= 305)
                return CardBrand.DinersClub;

            if (n.StartsWith("36") || n.StartsWith("38"))
                return CardBrand.DinersClub;
        }

        // JCB: 3528-3589 e 16-19 dígitos
        if (len >= 16 && len <= 19)
        {
            int prefix4 = int.Parse(n.Substring(0, 4));
            if (prefix4 >= 3528 && prefix4 <= 3589)
                return CardBrand.Jcb;
        }

        return CardBrand.Unknown;
    }
}
