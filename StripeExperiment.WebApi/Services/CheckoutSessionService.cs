using Stripe;

namespace StripeExperiment.Services;

public class CheckoutSessionService;
{
    private readonly StripeClient _client;
    
    public CheckoutSessionService(StripeClient client)
    {
        _client = client;
    }
}