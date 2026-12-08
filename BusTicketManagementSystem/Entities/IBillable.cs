namespace BusTicketingSystem.Entities
{
    /// <summary>
    /// Contract for billable payment entities capable of producing formatted receipts.
    /// </summary>
    public interface IBillable
    {
        decimal Amount { get; }
        string Method { get; }
        string Status { get; }
        string PrintReceipt();
    }
}
