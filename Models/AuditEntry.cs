namespace connector_studio_sample.Models;

public class AuditEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string UserId { get; init; }
    public required AuditAction Action { get; init; }
    public required string EntityType { get; init; }
    public string? EntityId { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public string? CorrelationId { get; init; }
}
