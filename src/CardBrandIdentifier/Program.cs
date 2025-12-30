using CardBrandIdentifier.Models;
using CardBrandIdentifier.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("========================================");
Console.WriteLine("🏳️ Identificador de Bandeira de Cartão");
Console.WriteLine("========================================");
Console.WriteLine("Digite o número do cartão (pode conter espaços ou hífens):");

var input = Console.ReadLine() ?? string.Empty;

var detector = new CardBrandDetector(
    normalizer: new InputNormalizer(),
    luhn: new LuhnValidator()
);

var result = detector.Detect(input, validateWithLuhn: true);

if (!result.IsValid)
{
    Console.WriteLine($"❌ Número inválido: {result.Message}");
    return;
}

Console.WriteLine($"✅ Bandeira identificada: {result.Brand}");
Console.WriteLine($"🔢 Número normalizado: {result.NormalizedNumber}");
