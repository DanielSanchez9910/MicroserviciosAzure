namespace ExchangeRateService.Models;

public record Currency(string CurrencyCode, string CurrencyName);

public record ExchangeRate(string BaseCurrencyCode, string TargetCurrencyCode, decimal Rate, DateTime Timestamp);

public record UpdateRateRequest(decimal Rate);
