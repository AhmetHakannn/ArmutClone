using ArmutClone;
using ArmutClone.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// !!! DÜNYANIN EN KRÝTÝK SERVÝSÝ: BLAZOR'IN DIÞARIYA HTTP ÝSTEÐÝ ATABÝLMESÝNÝ SAÐLIYOR !!!
builder.Services.AddScoped(sp => new HttpClient());
builder.Services.AddSingleton<GirisServisi>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();