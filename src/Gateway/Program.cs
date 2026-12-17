using HotChocolate.Language;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("fusion");

builder
    .AddGraphQLGateway()
    .AddFileSystemConfiguration("gateway.far")
    .ModifyRequestOptions(o =>
    {
        o.AllowOperationPlanRequests = true;
        o.IncludeExceptionDetails = true;
        o.DefaultErrorHandlingMode = ErrorHandlingMode.Null;
    });

var app = builder.Build();

app.MapGraphQL();
app.Run();
