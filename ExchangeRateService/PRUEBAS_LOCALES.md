# Pruebas en local (antes de publicar en Azure)

```
> Monedas
[{"currencyCode":"COP","currencyName":"Colombian Peso"},{"currencyCode":"EUR","currencyName":"Euro"},{"currencyCode":"GBP","currencyName":"British Pound"},{"currencyCode":"USD","currencyName":"United States Dollar"}]  [HTTP 200]

> Consultar USD/EUR
{"baseCurrencyCode":"USD","targetCurrencyCode":"EUR","rate":0.92,"timestamp":"2026-12-14T19:38:53.7814067Z"}  [HTTP 200]

> No existe
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"detail":"No existe la tasa de USD a XXX.","traceId":"00-3111ed139545db752aa9027f2b2033f6-196dbcb11532fe08-00"}  [HTTP 404]

> Actualizar sin clave
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"detail":"Falta la clave o es incorrecta.","traceId":"00-4c10633c13e74dbf1c0a176925d46e98-50a1e95198855f8b-00"}  [HTTP 401]

> Actualizar con clave
{"baseCurrencyCode":"USD","targetCurrencyCode":"EUR","rate":0.95,"timestamp":"2026-12-14T19:38:53.8832509Z"}  [HTTP 200]

> Tasa negativa
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"Bad Request","status":400,"detail":"La tasa debe ser mayor que cero.","traceId":"00-381a6093fe310414c6d6a4d38bdab7a9-dbf8fe049c4ab7c7-00"}  [HTTP 400]

> Historial
[{"baseCurrencyCode":"USD","targetCurrencyCode":"EUR","rate":0.92,"timestamp":"2026-12-14T19:38:53.7814067Z"},{"baseCurrencyCode":"USD","targetCurrencyCode":"EUR","rate":0.95,"timestamp":"2026-12-14T19:38:53.8832509Z"}]  [HTTP 200]

> Salud
Healthy  [HTTP 200]

```
