using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var environmentVariables = new Dictionary<string, string>
{
    { "TEAMSFX_NOTIFICATION_STORE_FILENAME", ".notification.playgroundstore.json" },
    { "UPDATE_TEAMS_APP", "false" },
    { "TEAMSFX_ENV", "playground" },
    { "M365_AGENTS_PLAYGROUND_TARGET_SDK",  "teams-ai-v2-dotnet" }
};

// TEAMS
builder.AddProject<Projects.M365AgentAspire_TeamsAPI>("m365agentaspire-teamsapi")
    .WithPlayground(Microsoft365AgentChannel.Teams, environments: environmentVariables);

//var teams = builder.AddProject<Projects.MyM365Agent3>("m365agentaspire-teamsapi")
//    //.WithHttpHealthCheck("/health")
//    .WithPlayground(Microsoft365AgentChannel.Teams, environments: environmentVariables);


// EMULATOR
//builder.AddProject<Projects.M365AgentAspire_EmulatorAPI>("m365agentaspire-emulatorapi")
//    .WithPlayground(Microsoft365AgentChannel.Emulator, environments: environmentVariables);

//builder.AddProject<Projects.M365AgentAspire_EmulatorAPI>("m365agentaspire-emulatorapi")
//    .WithPlayground(Microsoft365AgentChannel.Teams, environments: environmentVariables);

//builder.AddProject<Projects.M365AgentAspire_EmulatorAPI>("m365agentaspire-emulatorapi")
//    .WithPlayground(Microsoft365AgentChannel.WebChat, environments: environmentVariables);

builder.Build().Run();
