using ChatServer.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel to listen on specific URL
builder.WebHost.UseUrls("http://localhost:5000");

// Add SignalR services
builder.Services.AddSignalR();

// Add CORS policy - More permissive for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Use CORS - MUST be before MapHub
app.UseCors("AllowAll");

// Map SignalR Hub
app.MapHub<ChatHub>("/chathub");

// Console output
Console.WriteLine("==============================================");
Console.WriteLine("  SignalR Chat Server is Running!");
Console.WriteLine("==============================================");
Console.WriteLine();
Console.WriteLine("  Server URL:  http://localhost:5000");
Console.WriteLine("  Hub Endpoint: http://localhost:5000/chathub");
Console.WriteLine();
Console.WriteLine("  Status: ✓ Ready to accept connections");
Console.WriteLine();
Console.WriteLine("  Client Configuration:");
Console.WriteLine("  - Make sure client URL is: http://localhost:5000/chathub");
Console.WriteLine("  - CORS is enabled for all origins");
Console.WriteLine();
Console.WriteLine("  Waiting for client connections...");
Console.WriteLine("  Press Ctrl+C to stop the server");
Console.WriteLine("==============================================");
Console.WriteLine();

app.Run();
