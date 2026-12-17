using Microsoft.Extensions.AI;

namespace Api_Internal_Agent.Common.Interfaces
{
    public interface IAgentTool
    {
        IEnumerable<AITool> GetTools();
    }
}
