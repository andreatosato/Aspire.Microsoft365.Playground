namespace Aspire.Hosting;

public class Microsoft365AgentSDKResource(string name, string command, string workingDirectory)
    : ExecutableResource(name, command, workingDirectory), IResourceWithServiceDiscovery;