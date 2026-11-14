using School.Application.Ports;
using School.Application.Products;
using School.Infrastructure.Adapters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IProductStore, InMemoryProductStore>();
builder.Services.AddSingleton<ProductCatalog>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { Status = "running" }));
app.MapGet("/health", () => Results.Ok(new { Status = "healthy" }));
app.MapGet("/products", (ProductCatalog catalog) => Results.Ok(catalog.All()));
app.MapPost("/products", (CreateProduct request, ProductCatalog catalog) =>
{
    var product = catalog.Add(request.Name);
    return Results.Created($"/products/{product.Id}", product);
});

app.Run();

public sealed record CreateProduct(string Name);
