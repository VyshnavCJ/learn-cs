using System.Net;
using System.Text;
using ExpenseTracker.Infrastructure.ExternalServices;

namespace ExpenseTracker.Tests;

public class CurrencyApiClientTests
{
    [Fact]
    public async Task GetCurrenciesAsync_DeserializesResponse()
    {
        var handler = new StubHttpMessageHandler(
            """{"USD":"United States Dollar","EUR":"Euro"}"""
        );
        using var httpClient = new HttpClient(handler);
        var client = new CurrencyApiClient(httpClient);

        var currencies = await client.GetCurrenciesAsync();

        Assert.Equal("United States Dollar", currencies["USD"]);
        Assert.Equal("Euro", currencies["EUR"]);
    }

    [Fact]
    public async Task GetCurrenciesAsync_WithEmptyResponse_Throws()
    {
        var handler = new StubHttpMessageHandler("null");
        using var httpClient = new HttpClient(handler);
        var client = new CurrencyApiClient(httpClient);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.GetCurrenciesAsync()
        );

        Assert.Equal("The currency API returned an empty response.", exception.Message);
    }

    private sealed class StubHttpMessageHandler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json"),
                }
            );
        }
    }
}
