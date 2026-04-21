using Stripe;
using Stripe.Checkout;
using StripeExperiment.Contracts;

namespace StripeExperiment.Services;

public sealed class CheckoutSessionService
{
    private readonly StripeClient _stripeClient;
    
    public CheckoutSessionService(StripeClient stripeClient)
    {
        _stripeClient = stripeClient;
    }

    public async Task<CheckoutSession> CreateAsync(CheckoutSessionCreateRequest request, CancellationToken ct)
    {
        // TODO: Fetch redirect domain from a setting instead of hardcoding
        var domain = "http://localhost:5173";
        var options = new SessionCreateOptions
        {
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    // TODO: Fetch price and quantity from a database instead of hardcoding
                    Price = "price_1TOkrTQY3octFmo5hpa8JH0Y",
                    Quantity = 1,
                },
            },
            Mode = "payment",
            SuccessUrl = domain + "?success=true",
        };
        Session session = _stripeClient.V1.Checkout.Sessions.Create(options);
        
        HttpClient client = new();
        var response = await client.GetAsync(session.Url, ct);
        return await response.Content.ReadFromJsonAsync<CheckoutSession>(ct);
    }
}