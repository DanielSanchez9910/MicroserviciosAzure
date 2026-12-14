using ExchangeRateService.Models;
using ExchangeRateService.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExchangeRateService.Controllers;

[ApiController]
[Route("api")]
public class ExchangeRateController : ControllerBase
{
    private readonly IExchangeRateService _service;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ExchangeRateController> _logger;

    public ExchangeRateController(IExchangeRateService service, IConfiguration configuration,
        ILogger<ExchangeRateController> logger)
    {
        _service = service;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpGet("currencies")]
    public IActionResult GetCurrencies() => Ok(_service.GetCurrencies());

    [HttpGet("exchange-rate/{baseCurrency}/{targetCurrency}")]
    public IActionResult Get(string baseCurrency, string targetCurrency)
    {
        var rate = _service.GetExchangeRate(baseCurrency, targetCurrency);
        return rate is null ? NotFoundRate(baseCurrency, targetCurrency) : Ok(rate);
    }

    [HttpGet("exchange-rate/{baseCurrency}/{targetCurrency}/history")]
    public IActionResult History(string baseCurrency, string targetCurrency)
    {
        var history = _service.GetHistory(baseCurrency, targetCurrency);
        return history.Count == 0 ? NotFoundRate(baseCurrency, targetCurrency) : Ok(history);
    }

    [HttpPut("exchange-rate/{baseCurrency}/{targetCurrency}")]
    public IActionResult Update(string baseCurrency, string targetCurrency, UpdateRateRequest request,
        [FromHeader(Name = "X-Api-Key")] string? apiKey)
    {
        // La API es pública: solo quien tenga la clave puede cambiar tasas.
        string? expected = _configuration["ApiKey"];
        if (string.IsNullOrEmpty(expected) || apiKey != expected)
            return Problem(detail: "Falta la clave o es incorrecta.", statusCode: 401);

        if (request.Rate <= 0)
            return Problem(detail: "La tasa debe ser mayor que cero.", statusCode: 400);
        if (string.Equals(baseCurrency, targetCurrency, StringComparison.OrdinalIgnoreCase))
            return Problem(detail: "Las dos monedas deben ser diferentes.", statusCode: 400);

        var rate = _service.UpdateExchangeRate(baseCurrency, targetCurrency, request.Rate);
        if (rate is null) return NotFoundRate(baseCurrency, targetCurrency);

        _logger.LogInformation("Tasa actualizada {Base}/{Target}: {Rate}",
            rate.BaseCurrencyCode, rate.TargetCurrencyCode, rate.Rate);
        return Ok(rate);
    }

    private ObjectResult NotFoundRate(string from, string to) =>
        Problem(detail: $"No existe la tasa de {from} a {to}.", statusCode: 404);
}
