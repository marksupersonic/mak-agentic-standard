using Mak.AgentStudio.Web.Components;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddRadzenComponents();
builder.Services.AddHttpClient("AgentStudioApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["AgentStudio:ApiBaseUrl"] ?? "https://localhost:7101");
    client.DefaultRequestHeaders.Add("X-MAK-API-KEY", builder.Configuration["MAK_API_KEY"] ?? string.Empty);
    client.DefaultRequestHeaders.Add("X-MAK-ACTOR", builder.Configuration["MAK_API_ACTOR"] ?? "studio-user");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
