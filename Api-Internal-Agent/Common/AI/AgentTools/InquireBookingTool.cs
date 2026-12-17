using Api_Internal_Agent.Common.Data;
using Api_Internal_Agent.Common.Entities;
using Api_Internal_Agent.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using System.ComponentModel;

namespace Api_Internal_Agent.Common.AI.AITools;

public sealed class InquireBookingTool(ApplicationDbContext db) : IAgentTool
{
    public IEnumerable<AITool> GetTools() =>
    [
        AIFunctionFactory.Create(InquireBookingAsync)
    ];

    [Description("الاستعلام عن تفاصيل وحالة حجز باستخدام رقم الحجز.")]
    public async Task<string> InquireBookingAsync(
        [Description("رقم الحجز مثل BK-1234")] string bookingCode,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = bookingCode.Trim().ToUpperInvariant();

        var booking = await db.Bookings
            .AsNoTracking()
            .Include(b => b.ServiceItem)
            .FirstOrDefaultAsync(b => b.BookingCode == normalizedCode, cancellationToken);

        if (booking is null)
            return $"لم يتم العثور على أي حجز برقم '{bookingCode}'.";

        var statusText = booking.Status switch
        {
            BookingStatus.PendingPayment => "بانتظار التأكيد والدفع (Pending Payment)",
            BookingStatus.Confirmed => "مؤكد ومدفوع (Confirmed)",
            BookingStatus.Cancelled => "ملغي (Cancelled)",
            _ => booking.Status.ToString()
        };

        var serviceDisplay = booking.ServiceItem is not null
            ? $"{booking.ServiceItem.NameAr} / {booking.ServiceItem.NameEn} ({booking.ServiceItem.Code})"
            : "غير محدد";

        return $"""
           تفاصيل الحجز ({booking.BookingCode}):
           - الحالة: {statusText}
           - الخدمة: {serviceDisplay}
           - العميل: {booking.CustomerName}
           - الموعد: {booking.PreferredDate}
           - المبلغ: {booking.Amount} جنيه
           """;
    }
}
