namespace Surescript.AuditWorker.Health;

public sealed class AuditHealthState
{
    public DateTime StartedUtc { get; } = DateTime.UtcNow;

    public DateTime? LastMessageReceivedUtc { get; private set; }
    public string? LastError { get; private set; }

    public bool QueueOk { get; private set; }
    public bool DbOk { get; private set; }

    public void MarkMessageReceived()
    {
        LastMessageReceivedUtc = DateTime.UtcNow;
        QueueOk = true;
        LastError = null;
    }

    public void MarkQueueError(string error)
    {
        QueueOk = false;
        LastError = error;
    }

    public void SetDbOk(bool ok) => DbOk = ok;


    /// <summary>
    /// This is called when a message is successfully processed and stored.
    /// Used by tests to simulate success.
    /// </summary>
    /// <param name="utcNow"></param>
    public void MarkSuccess(DateTime utcNow)
    {
        LastMessageReceivedUtc = utcNow;
        QueueOk = true;
        DbOk = true;
        LastError = null;
    }

    /// <summary>
    /// Marks the current queue state as poisoned due to an error.
    /// Used by tests to simulate poison message handling.
    /// </summary>
    /// <remarks>This method sets the queue state to indicate that the bus is operational but the payload is
    /// invalid. The
    /// <paramref name="error"/> parameter provides additional context about the issue.</remarks>
    /// <param name="error">A description of the error that caused the queue to be marked as poisoned. Cannot be null or empty.</param>
    public void MarkPoison(string error)
    {
        QueueOk = true; // bus fine, payload bad
        LastError = error;
    }
}