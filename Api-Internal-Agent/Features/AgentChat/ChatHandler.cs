using Api_Internal_Agent.Common.AI;
using Api_Internal_Agent.Common.Data;
using Api_Internal_Agent.Common.Entities;
using Api_Internal_Agent.Common.Prompts;
using Api_Internal_Agent.Common.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using System.Text;

namespace Api_Internal_Agent.Features.AgentChat;

public sealed class ChatHandler(
    ApplicationDbContext db,
    AgentFactory agentFactory,
    IOptions<LlamaServerOptions> options)
{
    private readonly LlamaServerOptions _options = options.Value;

    public async Task<ChatResponse> HandleAsync(ChatRequest request, CancellationToken ct)
    {
        var sessionId = NormalizeSessionId(request.SessionId);
        var messages = await BuildMessagesAsync(sessionId, request.Message, ct);

        var (client, chatOptions) = agentFactory.CreateAgent();
        var response = await client.GetResponseAsync(messages, chatOptions, ct);
        var replyText = string.IsNullOrWhiteSpace(response.Text)
            ? "لم أتمكن من صياغة رد واضح، يرجى المحاولة مرة أخرى."
            : response.Text;

        await SaveTurnAsync(sessionId, request.Message, replyText, ct);
        return new ChatResponse(sessionId, replyText);
    }

    public async IAsyncEnumerable<ChatStreamChunk> HandleStreamAsync(
        ChatRequest request,
        [EnumeratorCancellation] CancellationToken ct)
    {
        var sessionId = NormalizeSessionId(request.SessionId);
        var messages = await BuildMessagesAsync(sessionId, request.Message, ct);

        var (client, chatOptions) = agentFactory.CreateAgent();
        var fullReplyBuilder = new StringBuilder();

        await foreach (var update in client.GetStreamingResponseAsync(messages, chatOptions, ct)
                           .WithCancellation(ct))
        {
            if (!string.IsNullOrEmpty(update.Text))
            {
                fullReplyBuilder.Append(update.Text);
                yield return new ChatStreamChunk(update.Text, Done: false);
            }
        }

        var finalReply = fullReplyBuilder.Length > 0
            ? fullReplyBuilder.ToString()
            : "لم أتمكن من صياغة رد واضح، يرجى المحاولة مرة أخرى.";

        await SaveTurnAsync(sessionId, request.Message, finalReply, ct);
        yield return new ChatStreamChunk(null, Done: true, FullReply: finalReply);
    }

    private static string NormalizeSessionId(string? sessionId) =>
        string.IsNullOrWhiteSpace(sessionId) ? "default-session" : sessionId.Trim();

    private async Task<List<ChatMessage>> BuildMessagesAsync(
        string sessionId,
        string currentMessage,
        CancellationToken ct)
    {
        var recentHistory = await db.ChatMessages
            .AsNoTracking()
            .Where(m => m.SessionId == sessionId)
            .OrderByDescending(m => m.Id)
            .Take(_options.HistoryLimit)
            .OrderBy(m => m.Id)
            .ToListAsync(ct);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, SystemPrompts.CustomerServiceAgent)
        };

        foreach (var item in recentHistory)
        {
            var role = item.Role == "assistant" ? ChatRole.Assistant : ChatRole.User;
            messages.Add(new ChatMessage(role, item.Content));
        }

        messages.Add(new ChatMessage(ChatRole.User, currentMessage));
        return messages;
    }

    private async Task SaveTurnAsync(
        string sessionId,
        string userMessage,
        string assistantReply,
        CancellationToken ct)
    {
        db.ChatMessages.AddRange(
            new ChatMessageEntity
            {
                SessionId = sessionId,
                Role = "user",
                Content = userMessage
            },
            new ChatMessageEntity
            {
                SessionId = sessionId,
                Role = "assistant",
                Content = assistantReply
            });

        await db.SaveChangesAsync(ct);
    }
}