using Api_Internal_Agent.Common.Data;
using Api_Internal_Agent.Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api_Internal_Agent.Features.Booking;

public static class ConfirmBookingEndpoint
{
    public static void MapConfirmBookingEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/bookings/{bookingCode}/confirm-payment", async (
            string bookingCode,
            ConfirmPaymentRequest request,
            ApplicationDbContext db,
            CancellationToken ct) =>
        {
            var code = bookingCode.Trim().ToUpperInvariant();
            var booking = await db.Bookings
                .Include(b => b.ServiceItem)
                .FirstOrDefaultAsync(b => b.BookingCode == code, ct);

            if (booking is null)
                return Results.NotFound(new { message = $"Booking '{code}' not found." });

            if (booking.Status == BookingStatus.Confirmed)
                return Results.Ok(new { booking.BookingCode, status = booking.Status.ToString(), message = "Booking is already confirmed." });

            if (booking.Status == BookingStatus.Cancelled)
                return Results.BadRequest(new { message = "Cannot confirm a cancelled booking." });

            if (string.IsNullOrWhiteSpace(request.PaymentReference))
                return Results.BadRequest(new { message = "PaymentReference is required to confirm payment." });

            booking.Status = BookingStatus.Confirmed;
            booking.PaidAtUtc = DateTime.UtcNow;

            await db.SaveChangesAsync(ct);

            return Results.Ok(new
            {
                booking.BookingCode,
                serviceAr = booking.ServiceItem?.NameAr,
                serviceEn = booking.ServiceItem?.NameEn,
                booking.CustomerName,
                booking.PreferredDate,
                booking.Amount,
                status = booking.Status.ToString(),
                booking.PaidAtUtc,
                message = "Payment confirmed. Booking is now Confirmed."
            });
        });
    }
}

public sealed record ConfirmPaymentRequest(string PaymentReference);