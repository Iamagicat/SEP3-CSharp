using BlazorClubClient.Auth;
using BlazorClubClient.Components;
using BlazorClubClient.Services;
using BlazorClubClient.Services.Contracts;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

var javaClubBaseAddress = new Uri("http://localhost:8080/"); // Java club server
var javaAuthBaseAddress = new Uri("http://localhost:8082/"); // Java auth server
var cSharpBaseAddress = new Uri("http://localhost:5240/"); // C# chat server
//debug
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(o => o.DetailedErrors = true);
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//debug
AppDomain.CurrentDomain.UnhandledException += (s, e) =>
{
    Console.WriteLine("UNHANDLED: " + e.ExceptionObject);
};

TaskScheduler.UnobservedTaskException += (s, e) =>
{
    Console.WriteLine("UNOBSERVED: " + e.Exception);
    e.SetObserved();
};

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("ServerAPI"));
builder.Services.AddHttpClient<IClubService, ClubServiceClient>(c => c.BaseAddress = cSharpBaseAddress);
builder.Services.AddHttpClient<IMessageService, MessageServiceClient>(c => c.BaseAddress = cSharpBaseAddress);
builder.Services.AddHttpClient<IChatService, ChatServiceClient>(c => c.BaseAddress = cSharpBaseAddress);
builder.Services.AddHttpClient<IUserService, UserServiceClient>(c => c.BaseAddress = javaAuthBaseAddress);

builder.Services.AddAuthenticationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthViewProvider>();
//builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
//    sp.GetRequiredService<AuthViewProvider>());

// Register service clients as scoped services
//builder.Services.AddScoped<UserServiceClient>(sp =>
//{
//    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
//    var httpClient = httpClientFactory.CreateClient();
//    httpClient.BaseAddress = authApiBaseAddress; // Auth server
//    var authProvider = sp.GetRequiredService<AuthViewProvider>();
//    return new UserServiceClient(httpClient, authProvider);
//});

builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<AuthViewProvider>());

var app = builder.Build();

//debug
app.UseAuthentication();
app.UseAuthorization();

// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Error", createScopeForErrors: true);
//     app.UseHsts();
//     app.UseHttpsRedirection();
// }

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
