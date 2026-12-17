
namespace Api_Internal_Agent.Features.AgentChat;

public sealed record ChatRequest(string SessionId, string Message);

public sealed record ChatResponse(string SessionId, string Reply);
public sealed record ChatStreamChunk(string? Delta, bool Done, string? FullReply = null);