using FastEndpoints;
using Scalar.AspNetCore;
using Stripe;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddFastEndpoints();
builder.Services.AddHttpClient();
builder.Services.AddSingleton(new StripeClient("sk_test_51TOjDGQY3octFmo5ezHfohUy6ceBUqmDPOEfkrIfusrKxj6m9qAWJr43XuwzhbKhUZmBFb1r0I5JhR8JhhH79zww00qgN0uIjr"));

var app = builder.Build();
app.UseFastEndpoints(fe =>
{
    fe.Errors.UseProblemDetails(pd =>
    {
        pd.IndicateErrorCode = true;
    });
});
// app.UseOpenApi(c => c.Path = "/openapi/{documentName}.json");
app.MapScalarApiReference();

app.Run();