using School.Application.Ports;
using School.Domain.Entities;

namespace School.Application.Products;

public sealed class ProductCatalog(IProductStore store)
{
    public IReadOnlyList<Product> All() => store.All();

    public Product Add(string name)
    {
        var product = new Product(Guid.NewGuid(), name);
        store.Add(product);
        return product;
    }
}
