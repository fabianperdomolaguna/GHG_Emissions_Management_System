using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace CEM.Api.Tests.Integration.Infrastructure;

public static class DatabaseSchema
{
    private const string DatabaseName = "emissions_data";
    private const string ScriptPath = "schema/schemas.sql";

    public static string ToApplicationConnectionString(string containerConnectionString)
    {
        return new SqlConnectionStringBuilder(containerConnectionString)
        {
            InitialCatalog = DatabaseName
        }.ConnectionString;
    }

    public static async Task ApplyAsync(string containerConnectionString)
    {
        var script = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, ScriptPath));

        await using var connection = new SqlConnection(containerConnectionString);
        await connection.OpenAsync();

        // The test database is created case-sensitive on purpose: it proves that
        // companies.name declares its collation instead of inheriting the server's.
        await using var create = connection.CreateCommand();
        create.CommandText =
            $"IF DB_ID(N'{DatabaseName}') IS NULL CREATE DATABASE [{DatabaseName}] COLLATE SQL_Latin1_General_CP1_CS_AS;";
        await create.ExecuteNonQueryAsync();

        foreach (var batch in SplitBatches(script))
        {
            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = batch;

                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            when (ex.Number == 2714 || ex.Number == 2627)
            {
                continue;
            }
        }
    }

    private static IEnumerable<string> SplitBatches(string script)
    {
        var batch = new StringBuilder();

        foreach (var line in script.Split('\n'))
        {
            if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
            {
                if (batch.Length > 0)
                {
                    yield return batch.ToString();
                    batch.Clear();
                }

                continue;
            }

            batch.AppendLine(line);
        }

        if (batch.Length > 0)
        {
            yield return batch.ToString();
        }
    }
}