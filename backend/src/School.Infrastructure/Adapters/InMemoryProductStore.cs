using School.Application.Ports;
using School.Domain.Entities;

namespace School.Infrastructure.Adapters;

public sealed class InMemoryProductStore : IProductStore
{
    private readonly List<Product> _products = [];

    public IReadOnlyList<Product> All() => _products;

    public void Add(Product product) => _products.Add(product);
}
