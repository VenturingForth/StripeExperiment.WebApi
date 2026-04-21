namespace StripeExperiment.Contracts;

public sealed class CheckoutAutomaticTax
{
    /// <summary>
    /// A unique identifier for the session.
    /// </summary>
    public string? ClientReferenceId { get; init; }
    /// <summary>
    /// The currency of the session. Must be a supported currency in lowercase ISO 4217 format.
    /// </summary>
    public string? Currency { get; init; } = "gbp";
    /// <summary>
    /// The ID of the customer for this session.
    /// </summary>
    public string? Customer { get; init; }
    /// <summary>
    /// If provided, this will be used when the Customer object is created.
    /// Otherwise, customers will be prompted for their email address.
    /// </summary>
    public string? CustomerEmail { get; init; }
}