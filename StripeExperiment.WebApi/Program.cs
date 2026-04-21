using FastEndpoints;
using Scalar.AspNetCore;
using Stripe;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddFastEndpoints();
builder.Services.AddHttpClient();
var stripeSecretKey = builder.Configuration["Stripe:SecretKey"]
    ?? throw new InvalidOperationException("Stripe:SecretKey is not configured.");
builder.Services.AddSingleton(new StripeClient(stripeSecretKey));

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