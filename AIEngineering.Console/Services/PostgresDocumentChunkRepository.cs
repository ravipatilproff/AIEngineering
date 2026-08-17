using AIEngineering.Console.Models;
using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using Pgvector;
using System.Data;

namespace AIEngineering.Console.Services;

public class PostgresDocumentChunkRepository : IDocumentChunkRepository
{
    private readonly string _connectionString;
    private readonly NpgsqlDataSource _dataSource;

    public PostgresDocumentChunkRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task AddAsync(DocumentChunk chunk)
    {
        await using var connection = await _dataSource.OpenConnectionAsync();

        const string sql = """
        INSERT INTO document_chunks
        (
            id,
            content,
            source,
            embedding
        )
        VALUES
        (
            @id,
            @content,
            @source,
            @embedding
        );
        """;

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", Guid.Parse(chunk.Id));
        command.Parameters.AddWithValue("content", chunk.Content);
        command.Parameters.AddWithValue("source", chunk.Source);

        var embeddingParameter = new NpgsqlParameter
        {
            ParameterName = "embedding",
            DataTypeName = "vector",
            Value = new Vector(chunk.Embedding)
        };
        command.Parameters.Add(embeddingParameter);

        await command.ExecuteNonQueryAsync();
    }

    //public async Task AddRangeAsync(
    //    IReadOnlyList<DocumentChunk> chunks)
    //{
    //    foreach (var chunk in chunks)
    //    {
    //        await AddAsync(chunk);
    //    }
    //}

    public async Task AddRangeAsync(
    IReadOnlyList<DocumentChunk> chunks)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var transaction =
            await connection.BeginTransactionAsync();

        const string sql = """
        INSERT INTO document_chunks
        (
            id,
            content,
            source,
            embedding
        )
        VALUES
        (
            @id,
            @content,
            @source,
            @embedding
        );
        """;

        await using var command =
            new NpgsqlCommand(sql, connection, transaction);

        var idParameter =
            command.Parameters.Add("id", NpgsqlDbType.Uuid);

        var contentParameter =
            command.Parameters.Add("content", NpgsqlDbType.Text);

        var sourceParameter =
            command.Parameters.Add("source", NpgsqlDbType.Text);

        command.Parameters.Add(
        new NpgsqlParameter
        {
            ParameterName = "embedding",
            Value = new Vector(chunks[0].Embedding)
        });


        foreach (var chunk in chunks)
        {
            idParameter.Value = Guid.Parse(chunk.Id);
            contentParameter.Value = chunk.Content;
            sourceParameter.Value = chunk.Source;
            command.Parameters["embedding"].Value = new Vector(chunk.Embedding);

            await command.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
    }

    public async Task<List<SearchResult>> SearchAsync(
    float[] embedding,
    int topK)
    {
        await using var connection = await _dataSource.OpenConnectionAsync();

        const string sql = """
        SELECT
            id,
            content,
            source,
            1 - (embedding <=> @embedding) AS similarity
        FROM document_chunks
        ORDER BY embedding <=> @embedding
        LIMIT @topK;
        """;

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "embedding",
            new Vector(embedding));

        command.Parameters.AddWithValue(
            "topK",
            topK);

        var results = new List<SearchResult>();

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var chunk = new DocumentChunk
            {
                Id = reader.GetGuid(0).ToString(),
                Content = reader.GetString(1),
                Source = reader.GetString(2)
            };

            var similarity = reader.GetDouble(3);

            results.Add(new SearchResult
            {
                Chunk = chunk,
                Score = similarity
            });
        }

        return results;
    }

    public async Task DeleteBySourceAsync(string source)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = """
        DELETE FROM document_chunks
        WHERE source = @source;
        """;

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("source", source);

        await command.ExecuteNonQueryAsync();
    }
}