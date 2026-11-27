using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;

namespace RigOpsAI.Foundation;

public sealed class FoundryOptions
{
    public const string Section = "Foundry";

    /// Entra audience for Foundry data-plane calls (current; not cognitiveservices.azure.com).
    public const string TokenScope = "https://ai.azure.com/.default";

    /// e.g. https://rigops-dev-foundry.openai.azure.com/openai/v1/   (trailing /openai/v1/ required)
    [Required, Url] public string OpenAIEndpoint { get; set; } = "";

    /// e.g. https://rigops-dev-foundry.services.ai.azure.com/api/projects/rigops-dev
    [Url] public string? ProjectEndpoint { get; set; }

    /// The DEPLOYMENT name, not the model name.
    [Required] public string ChatDeployment { get; set; } = "";

    /// Set for a user-assigned managed identity; leave empty for system-assigned.
    public string? ManagedIdentityClientId { get; set; }

    [Range(0, 5)] public int MaxRetries { get; set; } = 2;
    [Range(5, 300)] public int NetworkTimeoutSeconds { get; set; } = 60;
    [Range(5, 300)] public int RequestTimeoutSeconds { get; set; } = 45;
    [Range(16, 16000)] public int MaxOutputTokens { get; set; } = 400;
    [Range(1000, long.MaxValue)] public long DailyTokenBudgetPerTenant { get; set; } = 200_000;
}

public static class Telemetry
{
    public const string SourceName = "RigOpsAI.Foundation";
}

/// In-memory per-tenant daily token meter. Good enough to SHOW the idea in Module 1.
/// It is per-instance and resets on restart — production moves it to Redis or the AI gateway
/// (APIM llm-token-limit with counter-key = tenant). See Module 1 §4, ADR-4.
public sealed class TenantTokenMeter
{
    private readonly ConcurrentDictionary<(string Tenant, DateOnly Day), long> _used = new();

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    public void Add(string tenant, long tokens) =>
        _used.AddOrUpdate((tenant, Today), tokens, (_, current) => current + tokens);

    public bool IsOverBudget(string tenant, long budget) =>
        _used.TryGetValue((tenant, Today), out var used) && used >= budget;
}
