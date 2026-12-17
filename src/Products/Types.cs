[assembly: Module("ProductsTypes")]

namespace Products;

public sealed record Product([property: ID<Product>, Shareable] int Id, string Name);

public static class ProductRepository
{
    private static readonly Product[] s_products =
    [
        new(1, "Table")
    ];

    public static Product? GetById(int id) => s_products.FirstOrDefault(p => p.Id == id);
}

[ObjectType<Product>]
public static partial class ProductNode
{
    [NodeResolver]
    public static Product? GetProductById(int id) => ProductRepository.GetById(id);
}

[QueryType]
public static partial class ProductQueries
{
    public static Product? GetProduct([ID<Product>] int id) => ProductRepository.GetById(id);
}
