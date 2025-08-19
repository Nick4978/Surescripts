using Surescript.AuditWorker.Models;

namespace Surescript.AuditWorker.Writers
{
    /// <summary>
    /// Defines the contract for writing audit log events to a persistence layer.
    /// </summary>
    public interface IAuditLogWriter
    {
        /// <summary>
        /// Persists an audit log entry to a storage system (e.g., database).
        /// </summary>
        /// <param name="log">The audit log data object containing event details.</param>
        /// <param name="rawJson">The raw JSON string representation of the event for traceability.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task WriteAsync(AuditLog log, string rawJson);
    }
}