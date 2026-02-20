using Azure.Identity;
using Azure.Monitor.Ingestion;
using connector_studio_sample.Models;
using Microsoft.Extensions.Options;

namespace connector_studio_sample.Services;

public class AuditService : IAuditService
{
    private readonly LogsIngestionClient _client;
    private readonly SentinelOptions _options;
    private readonly ILogger<AuditService> _logger;

    public AuditService(IOptions<SentinelOptions> options, ILogger<AuditService> logger)
    {
        _options = options.Value;
        _logger = logger;

        var credential = new ClientSecretCredential(
            _options.TenantId,
            _options.ClientId,
            _options.ClientSecret
        );

        _client = new LogsIngestionClient(new Uri(_options.DceEndpoint), credential);
    }

    public async Task RecordAsync(AuditEntry entry)
    {
        var payload = new[]
        {
            new
            {
                TimeGenerated = entry.Timestamp,
                entry.UserId,
                Action = entry.Action.ToString(),
                entry.EntityType,
                entry.EntityId,
                entry.CorrelationId,
            },
        };

        await _client.UploadAsync(_options.DcrImmutableId, _options.StreamName, payload);
    }
}
