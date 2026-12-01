using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace TaskFlow.Testes.Api;

/// <summary>
/// Sobe a API de verdade para os testes, usando um banco SQLite temporário
/// em vez do taskflow.db do projeto.
/// </summary>
public sealed class TaskFlowApiFactory : WebApplicationFactory<Program>
{
    private readonly string _caminhoBanco = Path.Combine(Path.GetTempPath(), $"taskflow-testes-{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:TaskFlow", $"Data Source={_caminhoBanco}");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        File.Delete(_caminhoBanco);
    }
}
