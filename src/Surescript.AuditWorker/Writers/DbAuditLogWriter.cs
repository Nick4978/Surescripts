using Surescript.AuditWorker.Data;
using Surescript.AuditWorker.Models;

namespace Surescript.AuditWorker.Writers
{
    /// <summary>
    /// Writes audit log events to the database using Entity Framework Core.
    /// </summary>
    public class DbAuditLogWriter : IAuditLogWriter
    {
        private readonly AuditDbContext _db;

        /// <summary>
        /// Initializes a new instance of the <see cref="DbAuditLogWriter"/> class.
        /// </summary>
        /// <param name="db">The database context used to persist audit logs.</param>
        public DbAuditLogWriter(AuditDbContext db) => _db = db;

        /// <summary>
        /// Persists an audit log entry to the database.
        /// </summary>
        /// <param name="log">The audit log data object containing details about the event.</param>
        /// <param name="rawJson">The raw JSON string representation of the event for traceability.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task WriteAsync(AuditLog log, string rawJson)
        {
            // Normalize timestamp
            var ts = log.Timestamp == default ? DateTime.UtcNow : log.Timestamp;

            var entity = new AuditEventRecord
            {
                TimestampUtc = ts,
                UserName = log.UserName,
                Method = log.Method,
                Path = log.Path,
                IpAddress = log.IpAddress,
                UserAgent = log.UserAgent,

                OutcomeCode = log.OutcomeCode,
                FailureReason = log.FailureReason,

                Category = log.Category,
                Action = log.Action,
                Provider = log.Provider,

                TokenType = log.TokenType,
                TokenExpiresAtUtc = log.TokenExpiresAtUtc,

                CorrelationId = log.CorrelationId,

                Meta = log.Meta,
                RawJson = rawJson
            };

            _db.AuditLogs.Add(entity);
            await _db.SaveChangesAsync();
        }
    }
}
