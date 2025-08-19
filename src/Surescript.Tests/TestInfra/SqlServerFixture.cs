using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Threading.Tasks;
using Testcontainers.MsSql;
using Xunit;

namespace Surescript.Tests.TestInfra;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private MsSqlContainer? _container;
    public string ConnectionString { get; private set; } = default!;

    // Set this env var locally to use your own SQL Server and skip Docker:
    //   SQLSERVER_TEST_CS="Server=localhost;Database=SurescriptTest;User Id=sa;Password=...;TrustServerCertificate=True"
    private static string? LocalCs => Environment.GetEnvironmentVariable("SQLSERVER_TEST_CS");

    public async Task InitializeAsync()
    {
        if (!string.IsNullOrWhiteSpace(LocalCs))
        {
            ConnectionString = LocalCs!;
            // Make sure DB exists
            await EnsureDatabaseAsync(ConnectionString);
            return;
        }

        // Fallback: start ephemeral SQL Server in Docker
        _container = new MsSqlBuilder()
            .WithPassword("P@ssw0rd12345!")
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();

        await _container.StartAsync();

        // Use a test DB name to keep it clean
        var master = _container.GetConnectionString();
        var csb = new SqlConnectionStringBuilder(master)
        {
            InitialCatalog = "SurescriptTest",
            TrustServerCertificate = true
        };
        ConnectionString = csb.ToString();
        await EnsureDatabaseAsync(ConnectionString);
    }

    public async Task DisposeAsync()
    {
        if (_container is not null)
            await _container.StopAsync();
    }

    private static async Task EnsureDatabaseAsync(string cs)
    {
        var builder = new SqlConnectionStringBuilder(cs);
        var dbName = builder.InitialCatalog;
        builder.InitialCatalog = "master";

        await using var masterConn = new SqlConnection(builder.ConnectionString);
        await masterConn.OpenAsync();

        await using (var cmd = masterConn.CreateCommand())
        {
            cmd.CommandText = $"IF DB_ID('{dbName}') IS NULL CREATE DATABASE [{dbName}]";
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
