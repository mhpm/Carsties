using System.Net;
using MongoDB.Driver;
using MongoDB.Entities;
using SearchService;
using Polly;
using Polly.Extensions.Http;

// Create the web application builder with command-line arguments
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient<AuctionSvcHttpClient>().AddPolicyHandler(GetRetryPolicy());

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseAuthorization();

// Map controllers to handle incoming HTTP requests
app.MapControllers();

try
{
    // Initialize the database asynchronously
    await DbInitializer.InitDb(app);
}
catch (Exception e)
{
    // Log any errors that occur during database initialization
    Console.WriteLine(e);
}

// Start the web application
app.Run();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound)
        .WaitAndRetryForeverAsync(_ => TimeSpan.FromSeconds(3));
}

