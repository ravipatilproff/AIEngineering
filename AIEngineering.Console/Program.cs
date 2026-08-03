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
builder.Services.AddSingleton<IConversationService, ConversationService>();

var host = builder.Build();
Console.WriteLine("AI Engineering Started...");

//var chatService = host.Services.GetRequiredService<IChatService>();
//var result = await chatService.AskAsync("Hello, how are you?");
//Console.WriteLine(result);
var chatService = host.Services.GetRequiredService<IChatService>();
var conversationService = host.Services.GetRequiredService<IConversationService>();
var conversation = conversationService.CreateConversation("AI Chat");
while(true)
{
    Console.Write("You: ");
    var prompt = Console.ReadLine();
    if (string.Equals(prompt, "exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }
    if(string.IsNullOrWhiteSpace(prompt))
    {
        continue;
    }
    conversationService.AddUserMessage(conversation, prompt);
    
    var assistantResponse = await chatService.AskAsync(conversation.Messages);
    conversationService.AddAssistantMessage(conversation, assistantResponse);
    Console.WriteLine($"AI: {assistantResponse}");
}