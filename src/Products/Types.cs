[assembly: Module("ProductsTypes")]

namespace Products;

[Node]
public sealed record Product(int Id, string Name)
{
    [NodeResolver]
    public static Product? Get(int id) => ProductRepository.GetById(id);
}

public static class ProductRepository
{
    private static readonly Product[] products =
    [
        new(1, "Table")
    ];

    public static Product? GetById(int id) => products.FirstOrDefault(p => p.Id == id);
}

[QueryType]
public static partial class ProductQueries
{
    // Commenting out this lookup field stops the gateway from returning an error as it should
    // [Lookup, Internal]
    // public static Product? GetProductById([ID<Product>] int id) => ProductRepository.GetById(id);
    
    public static Product GetExampleProduct() => ProductRepository.GetById(1)!;
}
