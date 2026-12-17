var builder = WebApplication.CreateBuilder(args);

builder
    .AddGraphQL("reviews")
    .AddReviewsTypes()
    .AddGlobalObjectIdentification(registerNodeInterface: false);

var app = builder.Build();

app.MapGraphQL();
app.Run();
