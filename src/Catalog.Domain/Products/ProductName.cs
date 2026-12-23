using Catalog.Domain.Common;

namespace Catalog.Domain.Products;

public sealed class ProductName : ValueObject
{
    public const int MinLength = 3;
    public const int MaxLength = 120;

    public string Value { get; }

    private ProductName(string value)
    {
        Value = value;
    }

    public static ProductName Create(string? value)
    {
        var normalized = value?.Trim() ?? string.Empty;

        if (normalized.Length < MinLength)
        {
            throw new DomainException($"O nome do produto deve ter pelo menos {MinLength} caracteres.");
        }

        if (normalized.Length > MaxLength)
        {
            throw new DomainException($"O nome do produto deve ter no máximo {MaxLength} caracteres.");
        }

        return new ProductName(normalized);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
