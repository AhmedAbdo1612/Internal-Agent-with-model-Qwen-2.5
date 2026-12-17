namespace Api_Internal_Agent.Common.Settings;

public sealed class LlamaServerOptions
{
    public const string SectionName = "LlamaServer";
    public string Endpoint { get; set; } = "http://localhost:8080/v1";
    public string ModelName { get; set; } = "qwen";
    public float Temperature { get; set; } = 0.2f;
    public int HistoryLimit { get; set; } = 16;
}
