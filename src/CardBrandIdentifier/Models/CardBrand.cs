namespace CardBrandIdentifier.Models;

public enum CardBrand
{
    Unknown = 0,
    Visa,
    MasterCard,
    AmericanExpress,
    Discover,
    DinersClub,
    Jcb
}

public sealed record CardBrandResult(
    bool IsValid,
    string Message,
    string NormalizedNumber,
    CardBrand Brand
);
