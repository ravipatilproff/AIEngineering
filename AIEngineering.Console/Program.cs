using AIEngineering.Console.Configuration;
using AIEngineering.Console.Models;
using AIEngineering.Console.Services;
using Microsoft.Extensions.AI;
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
builder.Services.AddSingleton<IDocumentService, DocumentService>();
builder.Services.AddSingleton<IDocumentEmbeddingService, DocumentEmbeddingService>();
builder.Services.AddSingleton<IChunkingService, ChunkingService>();
builder.Services.AddSingleton<IEmbeddingService, GeminiEmbeddingService>();
builder.Services.AddSingleton<IVectorSearchService, VectorSearchService>();
builder.Services.AddSingleton<IPromptBuilder, PromptBuilder>();

var host = builder.Build();
Console.WriteLine("AI Engineering Started...");

var documentService =
    host.Services.GetRequiredService<IDocumentService>();

var document = await documentService.LoadDocumentAsync(
    "Data/hr-policy.txt");

//Console.WriteLine(document);

var chatService = host.Services.GetRequiredService<IChatService>();
var conversationService = host.Services.GetRequiredService<IConversationService>();
var chunkingService = host.Services.GetRequiredService<IChunkingService>();
var documentEmbeddingService = host.Services.GetRequiredService<IDocumentEmbeddingService>();
var promptBuilder = host.Services.GetRequiredService<IPromptBuilder>();

var conversation = conversationService.CreateConversation("AI Chat");


var chunks = chunkingService.CreateChunks(document, "Data/hr-policy.txt");
Console.WriteLine($"Total chunks: {chunks.Count}");

foreach (var chunk in chunks)
{
    Console.WriteLine("===== CHUNK =====");
    Console.WriteLine(chunk.Content);
}
await documentEmbeddingService.EmbedChunksAsync(chunks);

var vectorSearchService =
    host.Services.GetRequiredService<IVectorSearchService>();


while (true)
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

    var vectorResult = await vectorSearchService.SearchAsync(prompt, chunks, 2);
    conversationService.AddUserMessage(conversation, prompt);

    foreach (var result in vectorResult)
    {
        Console.WriteLine($"Score: {result.Score:F4}");
        Console.WriteLine(result.Chunk.Content);
        Console.WriteLine("--------------------");
    }

    //Console.WriteLine("===== RETRIEVED CHUNKS =====");

    //foreach (var chunk in relevantChunks)
    //{
    //    Console.WriteLine(chunk.Content);
    //}

    //Console.WriteLine("============================");

    var chatRequest = promptBuilder.Build(conversation, vectorResult.Select(y=>y.Chunk).ToList());

    //Console.WriteLine("===== FINAL USER MESSAGE =====");
    //Console.WriteLine(chatRequest.Messages.Last().Content);
    //Console.WriteLine("================================");

    //foreach (var message in chatRequest.Messages)
    //{
    //    Console.WriteLine($"{message.Role}: {message.Content}");
    //}


    var assistantResponse = await chatService.AskAsync(chatRequest);
    conversationService.AddAssistantMessage(conversation, assistantResponse);
    Console.WriteLine($"AI: {assistantResponse}");
}