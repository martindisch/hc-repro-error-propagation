var builder = WebApplication.CreateBuilder(args);

builder
    .AddGraphQL("reviews")
    .AddReviewsTypes()
    .AddGlobalObjectIdentification(o => o.MarkNodeFieldAsLookup = true);

var app = builder.Build();

app.MapGraphQL();
app.Run();
