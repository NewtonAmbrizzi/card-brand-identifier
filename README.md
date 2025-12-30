# 🏳️ Identificador de Bandeira de Cartão (C# / .NET 8)

Aplicação console em .NET que identifica a **bandeira do cartão de crédito** (Visa, MasterCard, Amex, etc.) a partir do número informado, usando regras de prefixo (IIN/BIN) e tamanho, com validação opcional pelo algoritmo de **Luhn**.

## ✅ Funcionalidades
- Normaliza a entrada (remove espaços e hífens, mantém apenas dígitos)
- Valida tamanho (13 a 19 dígitos)
- (Padrão) Valida o número com **Luhn**
- Identifica a bandeira:
  - Visa
  - MasterCard (51–55 e 2221–2720)
  - American Express (34/37)
  - Discover (6011, 65, 644–649)
  - Diners Club (300–305, 36, 38)
  - JCB (3528–3589)

## 🧪 Testes
O projeto inclui testes unitários com xUnit:
- Validação de bandeiras por números de exemplo
- Validação de Luhn
- Normalização de entrada

## 📦 Como executar

### Requisitos
- .NET SDK 8+

### Rodar a aplicação
```bash
dotnet run --project src/CardBrandIdentifier/CardBrandIdentifier.csproj
