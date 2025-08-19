namespace Surescript.Shared.Models;

public enum AuditSink { Sql, Blob, Both }

public sealed class AuditOptions
{
    public AuditSink Sink { get; set; } = AuditSink.Sql;

    // SQL
    public string? SqlConnectionString { get; set; }      // separate HIPAA-compliant DB
    public string TableName { get; set; } = "AuditLog";   // override if needed

    // Blob
    public string? BlobConnectionString { get; set; }
    public string Container { get; set; } = "audit";
    public string Prefix { get; set; } = "audit";         // blob path prefix, e.g. "audit"
}