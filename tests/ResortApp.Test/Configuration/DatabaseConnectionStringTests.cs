using Microsoft.Extensions.Configuration;
using ResortApp.Infrastructure.Data;

namespace ResortApp.Test.Configuration;

public class DatabaseConnectionStringTests
{
    [Fact]
    public void Build_CombinesRequiredSettingsAndUsesSecureCertificateDefault()
    {
        var configuration = CreateConfiguration();

        var connectionString = DatabaseConnectionString.Build(configuration);
        var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString);

        Assert.Equal("localhost,1433", builder.DataSource);
        Assert.Equal("ResortAppDb", builder.InitialCatalog);
        Assert.Equal("resortapp", builder.UserID);
        Assert.Equal("test-password", builder.Password);
        Assert.False(builder.TrustServerCertificate);
        Assert.True(builder.MultipleActiveResultSets);
    }

    [Fact]
    public void Build_AllowsExplicitTrustSetting()
    {
        var configuration = CreateConfiguration();
        configuration["DB_TRUST_SERVER_CERTIFICATE"] = "true";

        var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(
            DatabaseConnectionString.Build(configuration));

        Assert.True(builder.TrustServerCertificate);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-boolean")]
    public void Build_RejectsInvalidTrustSetting(string value)
    {
        var configuration = CreateConfiguration();
        configuration["DB_TRUST_SERVER_CERTIFICATE"] = value;

        var exception = Assert.Throws<InvalidOperationException>(
            () => DatabaseConnectionString.Build(configuration));

        Assert.Contains("DB_TRUST_SERVER_CERTIFICATE", exception.Message);
    }

    [Fact]
    public void Build_ReportsMissingRequiredSettingsWithoutExposingSecrets()
    {
        var configuration = new ConfigurationManager();

        var exception = Assert.Throws<InvalidOperationException>(
            () => DatabaseConnectionString.Build(configuration));

        Assert.Contains("DB_HOST", exception.Message);
        Assert.Contains("DB_DATABASE", exception.Message);
        Assert.Contains("DB_USERNAME", exception.Message);
        Assert.Contains("DB_PASSWORD", exception.Message);
    }

    private static ConfigurationManager CreateConfiguration()
    {
        var configuration = new ConfigurationManager();
        configuration["DB_HOST"] = "localhost,1433";
        configuration["DB_DATABASE"] = "ResortAppDb";
        configuration["DB_USERNAME"] = "resortapp";
        configuration["DB_PASSWORD"] = "test-password";
        return configuration;
    }
}
