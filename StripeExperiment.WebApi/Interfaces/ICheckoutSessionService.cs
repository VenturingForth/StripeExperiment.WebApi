using StripeExperiment.Contracts;

namespace StripeExperiment.Interfaces;

public interface ICheckoutSessionService
{
    public Task<CheckoutSession> CreateAsync(CheckoutSessionCreateRequest request, CancellationToken ct);
}