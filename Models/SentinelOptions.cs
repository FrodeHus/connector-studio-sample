namespace connector_studio_sample.Models;

public class SentinelOptions
{
    public required string TenantId { get; init; }
    public required string ClientId { get; init; }
    public required string ClientSecret { get; init; }
    public required string DceEndpoint { get; init; }
    public required string DcrImmutableId { get; init; }
    public required string StreamName { get; init; }
}
