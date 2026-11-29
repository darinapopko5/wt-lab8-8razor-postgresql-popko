using Npgsql;
namespace MusicLibrary.Persistence;
public static class ProgramHelpers
{
    public static string ResolveConnectionString(IConfiguration configuration)
    {
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        if (!string.IsNullOrWhiteSpace(databaseUrl))
        {
            var uri = new Uri(databaseUrl);
            var credentials = Uri.UnescapeDataString(uri.UserInfo).Split(':', 2);
            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.Port > 0 ? uri.Port : 5432,
                Database = uri.AbsolutePath.Trim('/'),
                Username = credentials.Length > 0 ? credentials[0] : string.Empty,
                Password = credentials.Length > 1 ? credentials[1] : string.Empty,
                SslMode = SslMode.Require,
                TrustServerCertificate = true
            };
            return builder.ConnectionString;
        }
        var configured = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(configured) && !configured.Contains("CHANGE_ME", StringComparison.OrdinalIgnoreCase)) return configured;
        throw new InvalidOperationException("Строка подключения не задана. Установите ConnectionStrings__DefaultConnection или DATABASE_URL.");
    }
}
