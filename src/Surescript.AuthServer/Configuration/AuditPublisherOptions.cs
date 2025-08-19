namespace Surescript.AuthServer.Configuration;

public sealed class AuditPublisherOptions
{
    public string? ServiceBusConnection { get; set; }
    public string QueueName { get; set; } = "audit-events";
}