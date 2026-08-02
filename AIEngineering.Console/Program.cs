using AIEngineering.Console.Configuration;
using AIEngineering.Console.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);

builder.Services.Configure<GeminiOptions>(builder.Configuration.GetSection(GeminiOptions.SectionName));

builder.Services.AddSingleton<IChatService, GeminiChatService>();

var host = builder.Build();
Console.WriteLine("AI Engineering Started...");

var chatService = host.Services.GetRequiredService<IChatService>();
var result = await chatService.AskAsync("Hello, how are you?");
Console.WriteLine(result);