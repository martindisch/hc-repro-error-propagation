[assembly: Module("ReviewsTypes")]

namespace Reviews;

public sealed record Product([property: ID<Product>, Shareable] int Id);

public sealed record Review(int Id, string Text, Product Product);

[QueryType]
public static partial class ReviewQueries
{
    private static readonly Review[] s_reviews =
    [
        new(1, "Great table!", new Product(1)),
        new(2, "Missing product!", new Product(2))
    ];

    public static IReadOnlyList<Review> GetReviews() => s_reviews;

    // Comment out this lookup field to see how the gateway response changes
    // when no direct @lookup for Product exists in the composed schema.
    [Lookup, Internal]
    public static Product? GetProductById([ID<Product>] int id) => new(id);
}
