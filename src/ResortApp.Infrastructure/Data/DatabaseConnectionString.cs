using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ResortApp.Infrastructure.Data;

public static class DatabaseConnectionString
{
    public static string Build(IConfiguration configuration)
    {
        var host = configuration["DB_HOST"];
        var database = configuration["DB_DATABASE"];
        var username = configuration["DB_USERNAME"];
        var password = configuration["DB_PASSWORD"];

        var missingSettings = new List<string>();
        if (string.IsNullOrWhiteSpace(host)) missingSettings.Add("DB_HOST");
        if (string.IsNullOrWhiteSpace(database)) missingSettings.Add("DB_DATABASE");
        if (string.IsNullOrWhiteSpace(username)) missingSettings.Add("DB_USERNAME");
        if (password is null) missingSettings.Add("DB_PASSWORD");

        if (missingSettings.Count > 0)
        {
            throw new InvalidOperationException(
                $"Missing database configuration: {string.Join(", ", missingSettings)}.");
        }

        var trustServerCertificateValue = configuration["DB_TRUST_SERVER_CERTIFICATE"];
        var trustServerCertificate = trustServerCertificateValue is null
            ? false
            : bool.TryParse(trustServerCertificateValue, out var parsedValue)
                ? parsedValue
                : throw new InvalidOperationException("DB_TRUST_SERVER_CERTIFICATE must be true or false.");

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = host!,
            InitialCatalog = database!,
            UserID = username!,
            Password = password!,
            TrustServerCertificate = trustServerCertificate,
            MultipleActiveResultSets = true
        };

        return builder.ConnectionString;
    }
}
