using ChaloStore.Orders;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using PactNet;
using PactNet.Verifier;
using Xunit;

namespace ChaloStore.IntegrationTests;

public sealed class PaymentContractTests
{
    [Fact]
    public async Task ChargeAsync_ShouldHonorPaymentContract()
    {
        var directory = Directory.CreateTempSubdirectory("chalostore-pact-");
        try
        {
            var config = new PactConfig { PactDir = directory.FullName };
            var pact = Pact.V4("Orders", "Payments", config)
                .WithHttpInteractions();
            pact.UponReceiving("a charge for a single order")
                .WithRequest(HttpMethod.Post, "/payments")
                .WithJsonBody(new { productId = 1, customerEmail = "ana@example.com" })
                .WillRespond()
                .WithStatus(System.Net.HttpStatusCode.OK);

            await pact.VerifyAsync(async context =>
            {
                using var client = new HttpClient { BaseAddress = context.MockServerUri };
                var gateway = new HttpPaymentGateway(client);
                var result = await gateway.ChargeAsync(new Order
                {
                    ProductId = 1,
                    CustomerEmail = "ana@example.com"
                });
                result.Success.Should().BeTrue();
            });

            // Stand-in provider. A deployed provider runs verification in its own pipeline.
            await using var provider = WebApplication.CreateBuilder().Build();
            provider.MapPost("/payments", (Charge charge) =>
                charge.ProductId > 0 && !string.IsNullOrWhiteSpace(charge.CustomerEmail)
                    ? Results.Ok() : Results.BadRequest());
            provider.Urls.Add("http://127.0.0.1:0");
            await provider.StartAsync();
            var file = directory.GetFiles("*.json").Single();
            using var verifier = new PactVerifier("Payments", new PactVerifierConfig());
            verifier.WithHttpEndpoint(new Uri(provider.Urls.Single()))
                .WithFileSource(file)
                .Verify();
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    public sealed record Charge(int ProductId, string CustomerEmail);
}
