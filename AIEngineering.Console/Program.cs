using AIEngineering.Console.Configuration;
using AIEngineering.Console.Models;
using AIEngineering.Console.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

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
builder.Services.AddSingleton<IDocumentChunkRepository, PostgresDocumentChunkRepository>();
builder.Services.AddSingleton<NpgsqlDataSource>(sp =>
{
    var connectionString =
        sp.GetRequiredService<IConfiguration>()
          .GetConnectionString("Postgres")
        ?? throw new InvalidOperationException(
            "Postgres connection string is not configured.");

    var dataSourceBuilder =
        new NpgsqlDataSourceBuilder(connectionString);

    dataSourceBuilder.UseVector();

    return dataSourceBuilder.Build();
});

var host = builder.Build();
Console.WriteLine("AI Engineering Started...");

var chatService = host.Services.GetRequiredService<IChatService>();
var conversationService = host.Services.GetRequiredService<IConversationService>();
var chunkingService = host.Services.GetRequiredService<IChunkingService>();
var documentEmbeddingService = host.Services.GetRequiredService<IDocumentEmbeddingService>();
var promptBuilder = host.Services.GetRequiredService<IPromptBuilder>();
var documentChunkRepository = host.Services.GetRequiredService<IDocumentChunkRepository>();
var vectorSearchService = host.Services.GetRequiredService<IVectorSearchService>();
var conversation = conversationService.CreateConversation("AI Chat");

if (args.Contains("--ingest"))
{
    var source = "Data/hr-policy.txt";
    var documentService = host.Services.GetRequiredService<IDocumentService>();
    var document = await documentService.LoadDocumentAsync(source);
    var chunks = chunkingService.CreateChunks(document, source);
    await documentEmbeddingService.EmbedChunksAsync(chunks);
    Console.WriteLine($"Total chunks: {chunks.Count}");
    await documentChunkRepository.DeleteBySourceAsync(source);
    await documentChunkRepository.AddRangeAsync(chunks);

    foreach (var chunk in chunks)
    {
        Console.WriteLine("===== CHUNK =====");
        Console.WriteLine(chunk.Content);
    }
}


while (true)
{
    Console.Write("You: ");
    var prompt = Console.ReadLine();
    if (string.Equals(prompt, "exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }
    if (string.IsNullOrWhiteSpace(prompt))
    {
        continue;
    }

    var vectorResult = await vectorSearchService.SearchAsync(prompt, 2);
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

    var chatRequest = promptBuilder.Build(conversation, vectorResult.Select(y => y.Chunk).ToList());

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