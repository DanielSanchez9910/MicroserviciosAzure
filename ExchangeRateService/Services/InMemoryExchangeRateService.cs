using System.Collections.Concurrent;
using ExchangeRateService.Models;

namespace ExchangeRateService.Services;

/// <summary>Datos en memoria: se pierden al reiniciar.</summary>
public class InMemoryExchangeRateService : IExchangeRateService
{
    private readonly ConcurrentDictionary<string, Currency> _currencies = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<(string, string), List<ExchangeRate>> _rates = new();

    public InMemoryExchangeRateService()
    {
        foreach (var currency in new[]
        {
            new Currency("USD", "United States Dollar"),
            new Currency("EUR", "Euro"),
            new Currency("GBP", "British Pound"),
            new Currency("COP", "Colombian Peso")
        })
            _currencies[currency.CurrencyCode] = currency;

        // Valores de ejemplo, no son tasas reales.
        UpdateExchangeRate("USD", "EUR", 0.92m);
        UpdateExchangeRate("USD", "GBP", 0.79m);
        UpdateExchangeRate("USD", "COP", 4000m);
        UpdateExchangeRate("EUR", "USD", 1.09m);
    }

    public IReadOnlyCollection<Currency> GetCurrencies() => _currencies.Values.OrderBy(c => c.CurrencyCode).ToList();

    public ExchangeRate? GetExchangeRate(string baseCurrencyCode, string targetCurrencyCode)
    {
        var (from, to) = Normalize(baseCurrencyCode, targetCurrencyCode);
        if (!Exists(from, to)) return null;
        if (from == to) return new ExchangeRate(from, to, 1m, DateTime.UtcNow);

        var history = GetHistory(from, to);
        return history.Count == 0 ? null : history[^1];
    }

    public IReadOnlyList<ExchangeRate> GetHistory(string baseCurrencyCode, string targetCurrencyCode)
    {
        if (!_rates.TryGetValue(Normalize(baseCurrencyCode, targetCurrencyCode), out var history))
            return Array.Empty<ExchangeRate>();

        lock (history) return history.ToList();
    }

    // Devuelve null si alguna moneda no existe.
    public ExchangeRate? UpdateExchangeRate(string baseCurrencyCode, string targetCurrencyCode, decimal newRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(newRate);

        var (from, to) = Normalize(baseCurrencyCode, targetCurrencyCode);
        if (!Exists(from, to)) return null;

        var rate = new ExchangeRate(from, to, newRate, DateTime.UtcNow);
        var history = _rates.GetOrAdd((from, to), _ => new List<ExchangeRate>());
        lock (history) history.Add(rate);
        return rate;
    }

    private bool Exists(string from, string to) => _currencies.ContainsKey(from) && _currencies.ContainsKey(to);

    private static (string, string) Normalize(string from, string to) =>
        (from.ToUpperInvariant(), to.ToUpperInvariant());
}
