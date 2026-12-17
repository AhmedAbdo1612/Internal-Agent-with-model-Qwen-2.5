namespace Api_Internal_Agent.Common.Entities;

public class Booking
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = string.Empty; // مثل: BK-4821
    public int ServiceItemId { get; set; }
    public ServiceItem? ServiceItem { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string PreferredDate { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.PendingPayment;
    public DateTime? PaidAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public enum BookingStatus
{
    PendingPayment = 0,
    Confirmed = 1,
    Cancelled = 2
}