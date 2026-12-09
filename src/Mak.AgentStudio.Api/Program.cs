using Mak.AgentStudio.Application;
using Mak.AgentStudio.Infrastructure;
using Mak.AgentStudio.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddAuthentication("MakApiKey").AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>("MakApiKey", _ => { });
builder.Services.AddAuthorization(options => options.AddPolicy("HumanApprover", policy => policy.RequireClaim("actor_type", "human")));
builder.Services.AddScoped<StudioService>();
builder.Services.AddScoped<IWorkflowExecutor, DeterministicWorkflowExecutor>();
builder.Services.AddStudioInfrastructure(builder.Configuration);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
