using Catalog.Domain.Common;

namespace Catalog.Domain.Products.Events;

public sealed record ProductCreated(Guid ProductId, string Name, DateTime OccurredOnUtc) : IDomainEvent
{
    public ProductCreated(Guid productId, string name)
        : this(productId, name, DateTime.UtcNow)
    {
    }
}
