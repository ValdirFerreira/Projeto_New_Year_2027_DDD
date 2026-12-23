using Catalog.Application.Abstractions;
using Catalog.Application.Common;
using Catalog.Domain.Products;

namespace Catalog.Application.Products;

public sealed class ProductAppService : IProductAppService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductAppService(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProductResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.ListAsync(cancellationToken);
        return products.Select(Map).ToList();
    }

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await GetRequiredProductAsync(id, cancellationToken);
        return Map(product);
    }

    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var product = Product.Create(request.Name, request.Description, request.Price, request.Stock, userId);
        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(product);
    }

    public async Task<ProductResponse> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = await GetRequiredProductAsync(id, cancellationToken);
        product.UpdateDetails(request.Name, request.Description, request.Price, request.Stock);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(product);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await GetRequiredProductAsync(id, cancellationToken);
        product.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Product> GetRequiredProductAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product ?? throw new NotFoundException("Produto não encontrado.");
    }

    private static ProductResponse Map(Product product) => new(
        product.Id,
        product.Name.Value,
        product.Description,
        product.Price.Amount,
        product.Price.Currency,
        product.Stock,
        product.IsActive,
        product.CreatedByUserId,
        product.CreatedAtUtc,
        product.UpdatedAtUtc);
}
