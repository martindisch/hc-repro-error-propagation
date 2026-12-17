var builder = DistributedApplication.CreateBuilder(args);

builder.AddNitroComposition();

var products = builder
    .AddDotnetProject("products", "../Products/Products.csproj")
    .WithHttpEndpoint(port: 5101, name: "http")
    .WithGraphQLHttpEndpoint();

var reviews = builder
    .AddDotnetProject("reviews", "../Reviews/Reviews.csproj")
    .WithHttpEndpoint(port: 5102, name: "http")
    .WithGraphQLHttpEndpoint();

builder
    .AddDotnetProject("gateway", "../Gateway/Gateway.csproj")
    .WithHttpEndpoint(port: 5100, name: "http")
    .WithNitroComposition()
    .WithReference(products)
    .WithReference(reviews);

builder.Build().Run();
