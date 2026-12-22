using System.Net.Http.Json;

namespace ChaloStore.Orders;

public sealed class HttpPaymentGateway : IPaymentGateway
{
    private readonly HttpClient _client;

    public HttpPaymentGateway(HttpClient client)
    {
        _client = client;
    }

    public async Task<PaymentResult> ChargeAsync(Order order)
    {
        var payload = new
        {
            order.ProductId,
            order.CustomerEmail
        };

        try
        {
            using var response = await _client.PostAsJsonAsync("/payments", payload);
            if (response.IsSuccessStatusCode)
            {
                return PaymentResult.Ok();
            }

            var message = await response.Content.ReadAsStringAsync();
            return PaymentResult.Fail(string.IsNullOrWhiteSpace(message) ? "Payment rejected" : message);
        }
        catch (HttpRequestException ex)
        {
            return PaymentResult.Fail(ex.Message);
        }
    }
}
