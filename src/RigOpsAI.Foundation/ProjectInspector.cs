using Azure.AI.Projects;
using Azure.Core;

namespace RigOpsAI.Foundation;

/// Control-plane-ish reads through the Foundry PROJECT endpoint (Azure.AI.Projects 3.x):
/// which model deployments and connections this project can see. Used by Exercise A to prove
/// the identity can reach the project before any model call is made.
public static class ProjectInspector
{
    public static async Task PrintAsync(Uri projectEndpoint, TokenCredential credential, CancellationToken ct = default)
    {
        var project = new AIProjectClient(projectEndpoint, credential);

        Console.WriteLine("Deployments:");
        await foreach (var d in project.Deployments.GetDeploymentsAsync(cancellationToken: ct))
            Console.WriteLine($"  {d.Name}");

        Console.WriteLine("Connections:");
        await foreach (var c in project.Connections.GetConnectionsAsync(cancellationToken: ct))
            Console.WriteLine($"  {c.Name}  ({c.Type})");
    }
}
