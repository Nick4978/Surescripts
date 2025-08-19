using System.Threading.Tasks;
using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.Services
{
    /// <summary>
    /// Defines a contract for publishing verification audit events to an external system
    /// (e.g., Azure Service Bus) for compliance and traceability.
    /// </summary>
    public interface IAuditPublisher
    {
        /// <summary>
        /// Publishes an audit event asynchronously to the configured message broker or logging system.
        /// </summary>
        /// <param name="auditEvent">The verification audit event containing details of the verification request and outcome.</param>
        /// <returns>A task representing the asynchronous publish operation.</returns>
        Task PublishAsync(VerificationAuditEvent auditEvent);
    }
}