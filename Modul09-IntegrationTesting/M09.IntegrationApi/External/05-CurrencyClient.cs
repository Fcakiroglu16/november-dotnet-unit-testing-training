using System.Net.Http.Json;

namespace M09.IntegrationApi.External;

public sealed record RateResponse(string Currency, decimal Rate);

public interface ICurrencyClient
{
    Task<decimal> GetTryRateAsync(string currency, CancellationToken cancellationToken = default);
}

public sealed class HttpCurrencyClient(HttpClient httpClient) : ICurrencyClient
{
    public async Task<decimal> GetTryRateAsync(string currency, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"rates/{currency}", cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw new KeyNotFoundException($"'{currency}' için kur bulunamadı.");
        }

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<RateResponse>(cancellationToken);

        return payload?.Rate ?? throw new InvalidOperationException("Kur yanıtı boş geldi.");
    }
}
