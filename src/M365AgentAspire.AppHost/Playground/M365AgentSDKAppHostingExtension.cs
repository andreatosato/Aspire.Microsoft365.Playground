using Aspire.Hosting.ApplicationModel;

namespace Aspire.Hosting;

public static class M365AgentSDKAppHostingExtension
{
    /// <summary>
    /// Adds a Microsoft 365 Agent Playground resource to the application that connects to the specified agent service.
    /// The playground supports different channels (Emulator, WebChat, Teams) for testing the agent.
    /// </summary>
    /// <typeparam name="T">The resource type that implements IResourceWithEndpoints</typeparam>
    /// <param name="builder">The resource builder for the agent service</param>
    /// <param name="channel">The channel to use for testing (Emulator, WebChat, or Teams). Default is Emulator.</param>
    /// <param name="name">The name of the playground resource. Default is "Microsoft-365-Agent-Playground".</param>
    /// <param name="args">
    /// Additional command-line arguments to pass to the agentsplayground CLI tool.
    /// Common authentication parameters that can be included:
    /// - "--client-id", "[value]": Client ID for Azure AD authentication
    /// - "--client-secret", "[value]": Client secret for Azure AD authentication  
    /// - "--tenant-id", "[value]": Tenant ID for Azure AD authentication
    /// 
    /// Example usage with authentication:
    /// <code>
    /// .WithPlayground(
    ///     channel: Microsoft365AgentChannel.Teams,
    ///     args: ["--client-id", "your-client-id", 
    ///            "--client-secret", "your-client-secret",
    ///            "--tenant-id", "your-tenant-id"]
    /// )
    /// </code>
    /// 
    /// Note: For production scenarios, consider using secure configuration sources like Azure Key Vault
    /// instead of hardcoding sensitive values like client secrets.
    /// </param>
    /// <returns>The resource builder for method chaining</returns>
    /// <exception cref="ArgumentNullException">Thrown when builder is null</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an invalid channel is specified</exception>
    public static IResourceBuilder<T> WithPlayground<T>(this IResourceBuilder<T> builder, Microsoft365AgentChannel channel = Microsoft365AgentChannel.Emulator, [ResourceName] string name = "Microsoft-365-Agent-Playground", Dictionary<string, string>? environments = null)
        where T : IResourceWithEndpoints
    {
        ArgumentNullException.ThrowIfNull(builder);

        string channelArgs = channel switch
        {
            Microsoft365AgentChannel.Emulator => "emulator",
            Microsoft365AgentChannel.WebChat => "webchat",
            Microsoft365AgentChannel.Teams => "msteams",
            Microsoft365AgentChannel.DirectLine => "directline",
            _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, null)
        };
        
        // Get the HTTPS endpoint of the agent service
        builder.Resource.TryGetEndpoints(out var endpoints);
        var endpointHttps = endpoints!.First(t => t.Name == "http");
        var appEndpoint = new Uri(string.Concat(endpointHttps.UriScheme, "://", endpointHttps.TargetHost, ":", endpointHttps.Port, "/api/messages"));
        
        environments ??= [];
        environments.Add("BOT_ENDPOINT", appEndpoint.ToString());
        environments.Add("DEFAULT_CHANNEL_ID", channelArgs);
        //environments.Add("TEAMSAPPTESTER_PORT", endpointHttps.Port!.ToString());

        var workingDirectory = PathNormalizer.NormalizePathForCurrentPlatform(builder.ApplicationBuilder.AppHostDirectory);
        var sdkResource = new Microsoft365AgentSDKResource(name, "agentsplayground", workingDirectory);

        //https://learn.microsoft.com/en-us/microsoft-365/agents-sdk/test-with-toolkit-project?tabs=windows
        var resource = builder.ApplicationBuilder
            .AddResource(sdkResource);

        if (environments?.Any() ?? false)
        {
            foreach(var env in environments)
            {
                resource.WithEnvironment(env.Key, env.Value);
            }
        }
        return builder;
    }
}

public enum Microsoft365AgentChannel
{
    Emulator = 1,
    WebChat = 2,
    Teams = 4,
    DirectLine = 8,
}

internal static class PathNormalizer
{
    public static string NormalizePathForCurrentPlatform(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return path;
        }

        // Fix slashes
        path = path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);

        return Path.GetFullPath(path);
    }
}
