using M365AgentAspire.ApiService.Controllers;
using Microsoft.Teams.Apps;
using Microsoft.Teams.Plugins.AspNetCore.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
var appBuilder = App.Builder();
builder.Services.AddSingleton<EchoController>();
builder.AddTeams(appBuilder);

var app = builder.Build(); 
app.UseTeams();
app.Run();