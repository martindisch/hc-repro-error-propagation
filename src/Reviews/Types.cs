[assembly: Module("ReviewsTypes")]

namespace Reviews;

[Node]
public sealed record Product(int Id)
{
    [NodeResolver]
    public static Product? Get(int id) => new(id);
}

[Node]
public sealed record Review(int Id, string Text, Product Product)
{
    [NodeResolver]
    public static Review? Get(int id) => ReviewRepository.GetById(id);
}

public static class ReviewRepository
{
    private static readonly Review[] reviews =
    [
        new(1, "Great table!", new Product(1)),
        new(2, "Missing product!", new Product(2))
    ];

    public static Review? GetById(int id) => reviews.FirstOrDefault(r => r.Id == id);
}

[QueryType]
public static partial class ReviewQueries
{
    public static Review GetReviewWithExistingProduct() => ReviewRepository.GetById(1)!;
    
    public static Review GetReviewWithMissingProduct() => ReviewRepository.GetById(2)!;
}
