# Connector Studio Sample

Demo ASP.NET Core 10 app that pushes audit entries to Microsoft Sentinel via the [Azure Monitor Logs Ingestion API](https://learn.microsoft.com/en-us/azure/azure-monitor/logs/logs-ingestion-api-overview).

## Prerequisites

- .NET 10 SDK
- A Microsoft Sentinel workspace with a [CCF Push connector](https://learn.microsoft.com/en-us/azure/sentinel/create-push-codeless-connector) deployed
- A Microsoft Entra app registration with the **Monitoring Metrics Publisher** role on the Data Collection Rule

## Configuration

The `Sentinel` section in `appsettings.json` configures the connection to your Sentinel workspace:

```json
{
  "Sentinel": {
    "TenantId": "<your-tenant-id>",
    "ClientId": "<your-client-id>",
    "ClientSecret": "<your-client-secret>",
    "DceEndpoint": "<your-dce-endpoint-uri>",
    "DcrImmutableId": "<your-dcr-immutable-id>",
    "StreamName": "Custom-AuditEntries"
  }
}
```

| Setting | Description |
|---|---|
| `TenantId` | Microsoft Entra tenant ID |
| `ClientId` | Application (client) ID of the Entra app registration |
| `ClientSecret` | Client secret for the Entra app registration |
| `DceEndpoint` | Data Collection Endpoint URI (e.g. `https://<name>.westeurope-1.ingest.monitor.azure.com`) |
| `DcrImmutableId` | Immutable ID of the Data Collection Rule |
| `StreamName` | Stream name declared in the DCR (must start with `Custom-`) |

All values are provided by the Sentinel CCF Push connector deployment step.

> For production use, store secrets in Azure Key Vault or user secrets rather than `appsettings.json`.

## How it works

1. `AuditService` authenticates to Microsoft Entra using OAuth 2.0 client credentials (`ClientSecretCredential`)
2. On each API call, an `AuditEntry` is created and pushed to the DCE via `LogsIngestionClient.UploadAsync`
3. The DCR transforms and routes the data into a custom Log Analytics table

## Audit payload

Each entry pushed to Sentinel has this shape:

```json
{
  "TimeGenerated": "2026-02-20T14:30:00.0000000Z",
  "UserId": "jdoe@example.com",
  "Action": "Read",
  "EntityType": "WeatherForecast",
  "EntityId": "42",
  "CorrelationId": "0HN8PQrst:00000001"
}
```

### Field reference

| Field | Type | Required | Default | Description |
|---|---|---|---|---|
| `TimeGenerated` | `DateTime` | No | `DateTime.UtcNow` | When the action occurred |
| `UserId` | `string` | Yes | - | The identity of the user who performed the action |
| `Action` | `string` | Yes | - | The type of action (Create, Read, Update, Delete) |
| `EntityType` | `string` | Yes | - | The type of entity the action was performed on |
| `EntityId` | `string?` | No | `null` | The identifier of the specific entity affected |
| `CorrelationId` | `string?` | No | `null` | Identifier for correlating related operations across requests |

## Project structure

```
├── Models/
│   ├── AuditAction.cs        # CRUD enum
│   ├── AuditEntry.cs          # Audit data model
│   └── SentinelOptions.cs     # Configuration model
├── Services/
│   ├── IAuditService.cs       # Service interface
│   └── AuditService.cs        # Sentinel push implementation
├── Program.cs                  # App setup, DI, and endpoints
└── appsettings.json            # Configuration
```

## Running

```bash
dotnet run
```

The `/weatherforecast` endpoint returns sample data and pushes an audit entry to Sentinel on each call.

## Querying in Sentinel

After data arrives (allow a few minutes for first ingestion):

```kusto
AuditEntries_CL
| where TimeGenerated > ago(1h)
| project TimeGenerated, UserId, Action, EntityType, EntityId, CorrelationId
| order by TimeGenerated desc
```
