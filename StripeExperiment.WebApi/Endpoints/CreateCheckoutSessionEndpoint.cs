using System.Net;
using FastEndpoints;
using StripeExperiment.Contracts;
using StripeExperiment.Interfaces;


namespace StripeExperiment.Endpoints;

public sealed class CreateCheckoutSessionEndpoint : Endpoint<CheckoutSessionCreateRequest, CheckoutSession>
{
    private readonly ICheckoutSessionService _checkoutSessionService;

    public CreateCheckoutSessionEndpoint(ICheckoutSessionService checkoutSessionService)
    {
        _checkoutSessionService = checkoutSessionService;
    }
    public override void Configure()
    {
        Post("/create-checkout-session");
        Summary(s =>
        {
            // TODO: Complete this summary config
            s.Summary = "Create a checkout session";
            s.Description = "Use this endpoint to create a checkout session";
            s.Responses[201] = "Checkout session has been created successfully";
            s.Responses[400] = "An incorrect request body was provided";
        });
    }

    public override async Task HandleAsync(CheckoutSessionCreateRequest request, CancellationToken ct)
    {
        try
        {
            var checkoutSession = await _checkoutSessionService.CreateAsync(request, ct);
            
            await SendAsync(checkoutSession, (int)HttpStatusCode.Created, ct);
        }
        catch (Exception ex)
        {
            ThrowError(message: ex.Message, errorCode: HttpStatusCode.BadRequest.ToString());
        }
    }
}