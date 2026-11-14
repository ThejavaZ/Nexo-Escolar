using School.Domain.Entities;

namespace School.Application.Ports;

public interface IProductStore
{
    IReadOnlyList<Product> All();

    void Add(Product product);
}
