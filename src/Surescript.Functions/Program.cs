
/// <summary>
/// Entry point for the Surescript Functions Worker.
/// Configures services, registers background workers, and runs the host.
/// </summary>
var builder = Host.CreateApplicationBuilder(args);

// --------------------
// Service Registration
// --------------------

builder.Services.AddLogging();


// --------------------
// Build and Run Host
// --------------------
var host = builder.Build();

// Starts the application host and begins processing background tasks.
host.Run();