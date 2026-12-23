using Catalog.Domain.Common;
using Catalog.Domain.Products.Events;

namespace Catalog.Domain.Products;

public sealed class Product : AggregateRoot
{
    public const int MaxDescriptionLength = 500;

    public ProductName Name { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;
    public int Stock { get; private set; }
    public bool IsActive { get; private set; }
    public string CreatedByUserId { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private Product()
    {
    }

    public static Product Create(
        string name,
        string? description,
        decimal price,
        int stock,
        string createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(createdByUserId))
        {
            throw new DomainException("O produto precisa de um usuário responsável pelo cadastro.");
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = ProductName.Create(name),
            Description = NormalizeDescription(description),
            Price = Money.Create(price),
            Stock = ValidateStock(stock),
            IsActive = true,
            CreatedByUserId = createdByUserId.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        product.Raise(new ProductCreated(product.Id, product.Name.Value));
        return product;
    }

    public void UpdateDetails(string name, string? description, decimal price, int stock)
    {
        EnsureActive();

        Name = ProductName.Create(name);
        Description = NormalizeDescription(description);
        Price = Money.Create(price);
        Stock = ValidateStock(stock);
        Touch();
    }

    public void ChangePrice(decimal price)
    {
        EnsureActive();
        Price = Money.Create(price);
        Touch();
    }

    public void AdjustStock(int quantity)
    {
        EnsureActive();
        Stock = ValidateStock(quantity);
        Touch();
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            throw new DomainException("O produto já está inativo.");
        }

        IsActive = false;
        Touch();
    }

    private void EnsureActive()
    {
        if (!IsActive)
        {
            throw new DomainException("Não é permitido alterar um produto inativo.");
        }
    }

    private void Touch() => UpdatedAtUtc = DateTime.UtcNow;

    private static int ValidateStock(int stock)
    {
        if (stock < 0)
        {
            throw new DomainException("O estoque não pode ser negativo.");
        }

        return stock;
    }

    private static string NormalizeDescription(string? description)
    {
        var normalized = description?.Trim() ?? string.Empty;

        if (normalized.Length > MaxDescriptionLength)
        {
            throw new DomainException($"A descrição deve ter no máximo {MaxDescriptionLength} caracteres.");
        }

        return normalized;
    }
}
