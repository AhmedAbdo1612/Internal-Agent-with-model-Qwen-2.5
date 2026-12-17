using Api_Internal_Agent.Common.Interfaces;
using Api_Internal_Agent.Common.Settings;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;
using System.ClientModel;

namespace Api_Internal_Agent.Common.AI;

public sealed class AgentFactory(
    IOptions<LlamaServerOptions> options,
    IEnumerable<IAgentTool> toolProviders)
{
    private readonly LlamaServerOptions _options = options.Value;

    public (IChatClient Client, ChatOptions ChatOptions) CreateAgent()
    {
        var openAiClient = new OpenAIClient(
            new ApiKeyCredential("local-no-key"),
            new OpenAIClientOptions
            {
                Endpoint = new Uri(_options.Endpoint),
                NetworkTimeout = TimeSpan.FromSeconds(600)
            });

        IChatClient chatClient = openAiClient
            .GetChatClient(_options.ModelName)
            .AsIChatClient()
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();

        var tools = toolProviders
            .SelectMany(provider => provider.GetTools())
            .ToList();

        var chatOptions = new ChatOptions
        {
           
            Tools = [.. tools]
        };

        return (chatClient, chatOptions);
    }
}