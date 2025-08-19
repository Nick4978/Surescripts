using Surescript.Shared.Models;

namespace Surescript.Shared.Services
{
    /// <summary>
    /// Defines an interface for auditing actions performed within the API.
    /// Implementations of this interface are responsible for recording
    /// audit events to a logging system, queue, or external service.
    /// </summary>
    public interface IAuditService
    {
        /// <summary>
        /// Logs an audit event asynchronously.
        /// </summary>
        /// <param name="log">The audit event containing details of the executed action.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task LogActionAsync(AuditEvent log);
    }
}