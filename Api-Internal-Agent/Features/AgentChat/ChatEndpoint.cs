using System.Text.Json;

namespace Api_Internal_Agent.Features.AgentChat;

public static class ChatEndpoint
{
    public static void MapChatEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/agent/chat", async (
            ChatRequest request,
            ChatHandler handler,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return Results.BadRequest(new { message = "Message is required." });

            var result = await handler.HandleAsync(request, ct);
            return Results.Ok(result);
        });

        app.MapPost("/api/agent/chat/stream", async (
            ChatRequest request,
            ChatHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(new { message = "Message is required." }, ct);
                return;
            }

            httpContext.Response.Headers.ContentType = "text/event-stream; charset=utf-8";
            httpContext.Response.Headers.CacheControl = "no-cache";
            httpContext.Response.Headers.Connection = "keep-alive";

            await foreach (var chunk in handler.HandleStreamAsync(request, ct))
            {
                var json = JsonSerializer.Serialize(chunk);
                await httpContext.Response.WriteAsync($"data: {json}\n\n", ct);
                await httpContext.Response.Body.FlushAsync(ct);
            }
        });
    }
}