# Despliegue en Azure Container Apps (Azure CLI)

Necesita Azure CLI, Docker Desktop y una suscripción de Azure. Estos recursos pueden generar costos.
Comandos para PowerShell, desde la carpeta del proyecto.

## 1. Variables e inicio de sesión
    $RG="rg-exchange-rate"
    $LOCATION="eastus"
    $ACR="acrtasas$(Get-Random -Maximum 99999)"
    $ENVNAME="env-exchange-rate"
    $APP="exchange-rate-api"
    $APIKEY="<escriba-una-clave-larga>"

    az login
    az account show
    az extension add --name containerapp --upgrade
    az provider register --namespace Microsoft.App --wait
    az provider register --namespace Microsoft.OperationalInsights --wait

## 2. Grupo de recursos y registro de contenedores
    az group create --name $RG --location $LOCATION
    az acr create --resource-group $RG --name $ACR --sku Basic

## 3. Construir y subir la imagen
    az acr login --name $ACR
    docker build -t "$ACR.azurecr.io/exchange-rate:v1" .
    docker push "$ACR.azurecr.io/exchange-rate:v1"

## 4. Crear la aplicación
    az containerapp env create --name $ENVNAME --resource-group $RG --location $LOCATION
    az containerapp create --name $APP --resource-group $RG --environment $ENVNAME `
      --image "$ACR.azurecr.io/exchange-rate:v1" `
      --registry-server "$ACR.azurecr.io" --registry-identity system `
      --target-port 8080 --ingress external `
      --min-replicas 1 --max-replicas 1 `
      --secrets "api-key=$APIKEY" --env-vars "ApiKey=secretref:api-key"

Una sola réplica, porque los datos están en memoria.

## 5. Obtener la dirección y probar
    $URL = az containerapp show --name $APP --resource-group $RG --query properties.configuration.ingress.fqdn -o tsv
    echo "https://$URL"
    curl.exe -i "https://$URL/api/exchange-rate/USD/EUR"
    curl.exe -i "https://$URL/api/exchange-rate/USD/XXX"
    Invoke-RestMethod -Method Put -Uri "https://$URL/api/exchange-rate/USD/EUR" `
      -Headers @{ "X-Api-Key" = $APIKEY } -ContentType "application/json" -Body '{"rate":0.95}'

Registros: `az containerapp logs show --name $APP --resource-group $RG --tail 50`

## 6. Al terminar (evita costos)
Borra todo lo creado en el grupo, sin posibilidad de recuperarlo:

    az group delete --name $RG

## Entrega
- URL publicada: _______________
- Capturas de las pruebas: _______________
