using ExchangeRateService.Models;

namespace ExchangeRateService.Services;

// Para usar otra base de datos o un proveedor externo basta con otra implementación.
public interface IExchangeRateService
{
    IReadOnlyCollection<Currency> GetCurrencies();
    ExchangeRate? GetExchangeRate(string baseCurrencyCode, string targetCurrencyCode);
    IReadOnlyList<ExchangeRate> GetHistory(string baseCurrencyCode, string targetCurrencyCode);
    ExchangeRate? UpdateExchangeRate(string baseCurrencyCode, string targetCurrencyCode, decimal newRate);
}
