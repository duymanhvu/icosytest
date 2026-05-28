using DynamicPortal.TEST.Services;
using DynamicPortal.TEST.Components;
using DynamicPortal.TEST.Infrastructure;
using DynamicPortal.TEST.Options;
using DynamicPortal.TEST.State;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddAntDesign();
builder.Services.AddLocalization();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection("Api"));
builder.Services.Configure<CatalogOptions>(builder.Configuration.GetSection("Catalog"));
builder.Services.Configure<UiLocalizationOptions>(builder.Configuration.GetSection("Localization"));
builder.Services.AddSingleton<ICatalogService, ConfigurationCatalogService>();
builder.Services.AddSingleton<CatalogState>();
builder.Services.AddSingleton<IMenuService, ConfigurationMenuService>();
builder.Services.AddScoped<UserSessionState>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<AuthenticationStateProvider, AppAuthenticationStateProvider>();
builder.Services.AddTransient<AuthHeaderHandler>();
builder.Services.AddHttpClient("Api", (sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<ApiOptions>>().Value;
    client.BaseAddress = new Uri(string.IsNullOrWhiteSpace(options.BaseUrl) ? "http://localhost/" : options.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
}).AddHttpMessageHandler<AuthHeaderHandler>();
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));
builder.Services.AddScoped(typeof(BaseApiService<>));
builder.Services.AddScoped<IFakeFormService, FakeFormService>();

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
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
