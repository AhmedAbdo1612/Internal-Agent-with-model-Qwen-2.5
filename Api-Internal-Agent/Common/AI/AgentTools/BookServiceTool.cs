using Api_Internal_Agent.Common.Data;
using Api_Internal_Agent.Common.Entities;
using Api_Internal_Agent.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using System.ComponentModel;

namespace Api_Internal_Agent.Common.AI.AITools;

public sealed class BookServiceTool(ApplicationDbContext db) : IAgentTool
{
    public IEnumerable<AITool> GetTools() =>
    [
        AIFunctionFactory.Create(CreatePendingBookingAsync)
    ];

    [Description("إنشاء حجز جديد للعميل بحالة (بانتظار التأكيد والدفع - PendingPayment). لا يصبح الحجز مؤكداً إلا بعد إتمام التأكيد والدفع.")]
    public async Task<string> CreatePendingBookingAsync(
        [Description("كود الخدمة مثل SRV-1")] string serviceCode,
        [Description("اسم العميل الكامل")] string customerName,
        [Description("الموعد المطلوب للحجز مثل: غداً الساعة 4 عصراً")] string preferredDate,
        CancellationToken cancellationToken = default)
    {
        var code = serviceCode.Trim().ToUpperInvariant();
        var service = await db.Services.FirstOrDefaultAsync
            (s => s.Code == code && s.IsActive, cancellationToken);

        if (service is null)
            return $"تعذر إنشاء الحجز: كود الخدمة '{serviceCode}' غير صحيح. استخدم أداة البحث أولاً للحصول على الكود الصحيح.";

        var bookingCode = $"BK-{Random.Shared.Next(1000, 9999)}";

        var booking = new Booking
        {
            BookingCode = bookingCode,
            ServiceItemId = service.Id,
            CustomerName = customerName.Trim(),
            PreferredDate = preferredDate.Trim(),
            Amount = service.Price,
            Status = BookingStatus.PendingPayment
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(cancellationToken);

        return $"""
               تم تسجيل طلب الحجز مبدئياً بحالة: بانتظار التأكيد والدفع (Pending Payment).
               - رقم الحجز: {bookingCode}
               - الخدمة: {service.NameAr} / {service.NameEn} ({service.Code})
               - العميل: {booking.CustomerName}
               - الموعد المقترح: {booking.PreferredDate}
               - المبلغ المطلوب للدفع: {booking.Amount} جنيه
               - الإجراء المطلوب: يجب على العميل تأكيد الحجز وإتمام الدفع عبر endpoint التأكيد (/api/bookings/{bookingCode}/confirm-payment) ليصبح الحجز مؤكداً (Confirmed).
               """;
    }
}