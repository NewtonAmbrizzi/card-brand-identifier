using CardBrandIdentifier.Models;
using CardBrandIdentifier.Services;
using Xunit;

namespace CardBrandIdentifier.Tests;

public class CardBrandDetectorTests
{
    private readonly CardBrandDetector _detector = new(
        normalizer: new InputNormalizer(),
        luhn: new LuhnValidator()
    );

    [Theory]
    [InlineData("4111 1111 1111 1111", CardBrand.Visa)]
    [InlineData("4012888888881881", CardBrand.Visa)]
    [InlineData("5555-5555-5555-4444", CardBrand.MasterCard)]
    [InlineData("2223000048400011", CardBrand.MasterCard)]
    [InlineData("378282246310005", CardBrand.AmericanExpress)]
    [InlineData("371449635398431", CardBrand.AmericanExpress)]
    [InlineData("6011111111111117", CardBrand.Discover)]
    [InlineData("30569309025904", CardBrand.DinersClub)]
    [InlineData("3530111333300000", CardBrand.Jcb)]
    public void Detect_ShouldReturnExpectedBrand_WhenValid(string input, CardBrand expected)
    {
        var result = _detector.Detect(input, validateWithLuhn: true);

        Assert.True(result.IsValid);
        Assert.Equal(expected, result.Brand);
    }

    [Fact]
    public void Detect_ShouldReturnInvalid_WhenEmpty()
    {
        var result = _detector.Detect("", validateWithLuhn: true);

        Assert.False(result.IsValid);
        Assert.Equal(CardBrand.Unknown, result.Brand);
    }

    [Fact]
    public void Detect_ShouldReturnInvalid_WhenLuhnFails()
    {
        var result = _detector.Detect("4111111111111112", validateWithLuhn: true);

        Assert.False(result.IsValid);
        Assert.Equal("Falhou na validação de Luhn.", result.Message);
    }

    [Fact]
    public void Detect_ShouldNormalizeInput()
    {
        var result = _detector.Detect("4111-1111 1111-1111", validateWithLuhn: true);

        Assert.True(result.IsValid);
        Assert.Equal("4111111111111111", result.NormalizedNumber);
    }
}
