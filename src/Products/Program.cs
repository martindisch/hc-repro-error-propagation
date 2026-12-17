var builder = WebApplication.CreateBuilder(args);

builder
    .AddGraphQL("products")
    .AddProductsTypes()
    .AddGlobalObjectIdentification(o => o.MarkNodeFieldAsLookup = true);

var app = builder.Build();

app.MapGraphQL();
app.Run();
