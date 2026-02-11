using System.Text.Json.Serialization;
using GrpcAPI;
using GrpcAPI.Services;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoRepositories;
using PersistenceContracts;
using PersistenceHandlers.Grpc;
using PersistenceHandlers.Mongo;
using PersistenceMainHandler;
using RepositoryContracts;
using WebApi.Hubs;

var builder = WebApplication.CreateBuilder(args);
//Allow to use http even if it is not secure
AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
// TODO: remove/disable when switching to HTTPS for gRPC

// --- Controllers + JSON enum as string ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// --- OpenAPI ---
builder.Services.AddOpenApi();

// --- SignalR ---
builder.Services.AddSignalR();

// --- MongoDB (from appsettings via MongoSettings) ---
builder.Services.Configure<MongoSettings>(
    builder.Configuration.GetSection("MongoSettings"));

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<MongoSettings>>().Value);

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<MongoSettings>();
    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var settings = sp.GetRequiredService<MongoSettings>();
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(settings.DatabaseName);
});

// --- Repositories ---
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IClubRepository, ClubServiceProto>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();

// --- gRPC client ---
builder.Services.AddSingleton<FindMyClubGrpcClient>();

// --- Handlers ---
builder.Services.AddScoped<MessageMongoHandler>();
builder.Services.AddScoped<ClubGrpcHandler>();
builder.Services.AddScoped<FindMyClubMainHandler>();

// --- CORS (Blazor client) ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "https://localhost:7244"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

// --- Development tools ---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// --- Middleware ---
// app.UseHttpsRedirection();

app.UseCors("BlazorClient");

// --- Endpoints ---
app.MapControllers();
//registering signalR hub for chat with /hubs/chat endpoint
app.MapHub<ChatHub>("/hubs/chat");

app.Run();
