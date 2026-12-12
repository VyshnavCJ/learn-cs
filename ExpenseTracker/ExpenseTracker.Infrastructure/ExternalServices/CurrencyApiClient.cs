using System.Net.Http.Json;

namespace ExpenseTracker.Infrastructure.ExternalServices;

public sealed class CurrencyApiClient(HttpClient httpClient)
{
    private static readonly Uri CurrenciesEndpoint = new(
        "https://api.frankfurter.dev/v1/currencies"
    );

    public async Task<IReadOnlyDictionary<string, string>> GetCurrenciesAsync(
        CancellationToken cancellationToken = default
    )
    {
        var currencies = await httpClient.GetFromJsonAsync<Dictionary<string, string>>(
            CurrenciesEndpoint,
            cancellationToken
        );

        return currencies
            ?? throw new InvalidOperationException("The currency API returned an empty response.");
    }
}
