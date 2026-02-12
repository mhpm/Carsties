using System.Net; // Import networking namespaces
using MongoDB.Driver; // Import MongoDB driver for database interactions
using MongoDB.Entities; // Import MongoDB.Entities for simplified database operations
using SearchService; // Import the SearchService namespace
using Polly; // Import Polly for resilience and transient-fault-handling
using Polly.Extensions.Http; // Import Polly extensions for HTTP Client
using MassTransit; // Import MassTransit for distributed applications

var builder = WebApplication.CreateBuilder(args); // Initialize the WebApplication builder

builder.Services.AddControllers(); // Register controller services

builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfiles).Assembly)); // Register AutoMapper and scan for mapping profiles

builder.Services.AddHttpClient<AuctionSvcHttpClient>().AddPolicyHandler(GetRetryPolicy()); // Register the HTTP client with a retry policy

builder.Services.AddAuthorization(); // Register authorization services to avoid startup crashes if middleware is present

builder.Services.AddMassTransit(x => // Add and configure MassTransit
{
    x.AddConsumersFromNamespaceContaining<AuctionCreatedConsumer>(); // Add consumers from the specified namespace
    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("search", false)); // Set the endpoint name formatter
    x.UsingRabbitMq((context, cfg) => // Configure MassTransit to use RabbitMQ
    {
        cfg.ConfigureEndpoints(context); // Automatically configure endpoints
    });
});

var app = builder.Build(); // Build the web application

app.UseAuthorization(); // Add authorization middleware to the pipeline

app.MapControllers(); // Map controller endpoints

try // Define a try block for database initialization
{
    await DbInitializer.InitDb(app); // Call the database initializer helper method
}
catch (Exception e) // Catch any exceptions that occur during initialization
{
    Console.WriteLine(e); // Output the exception details to the console
}

app.Run(); // Run the application and start listening for requests

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy() // Define the HTTP retry policy
{
    return HttpPolicyExtensions // Use Polly's HTTP extensions
        .HandleTransientHttpError() // Handle typical transient errors
        .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound) // Handle 404 as a transient error
        .WaitAndRetryForeverAsync(_ => TimeSpan.FromSeconds(3)); // Retry indefinitely
}
