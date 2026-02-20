using connector_studio_sample.Models;

namespace connector_studio_sample.Services;

public interface IAuditService
{
    Task RecordAsync(AuditEntry entry);
}
