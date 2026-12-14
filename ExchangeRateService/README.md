# Microservicio de tasas de cambio

## Modelo de datos
- **Currency**: CurrencyCode (clave) y CurrencyName.
- **ExchangeRate**: BaseCurrencyCode, TargetCurrencyCode, Rate y Timestamp.
- Relación: cada ExchangeRate apunta a dos Currency (origen y destino). Se guarda el historial
  por cada par; la tasa actual es la última.
- Los datos están en memoria y se pierden al reiniciar. Las tasas iniciales son de ejemplo.
- Para crecer: otra implementación de `IExchangeRateService` (SQLite, proveedor externo).

## Direcciones
| Método | Dirección | Respuestas |
|---|---|---|
| GET | /api/currencies | 200 |
| GET | /api/exchange-rate/{base}/{destino} | 200, 404 |
| GET | /api/exchange-rate/{base}/{destino}/history | 200, 404 |
| PUT | /api/exchange-rate/{base}/{destino} con `{"rate":0.95}` y encabezado `X-Api-Key` | 200, 400, 401, 404 |
| GET | /health | 200 |

## Probar en el computador
    dotnet run
    # o con Docker
    docker build -t exchange-rate:v1 .
    docker run -p 8080:8080 -e ApiKey=clave-de-prueba exchange-rate:v1
    curl http://localhost:8080/api/exchange-rate/USD/EUR

## Publicar en Azure
Ver DESPLIEGUE_AZURE.md.
