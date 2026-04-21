namespace StripeExperiment.Contracts;

public sealed class CheckoutSession
{
    public required string Id { get; init; }
    public required CheckoutAutomaticTax AutomaticTax { get; init; }
    
}