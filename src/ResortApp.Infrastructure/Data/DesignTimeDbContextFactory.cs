using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ResortApp.Infrastructure.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
            var currentDirectory = Directory.GetCurrentDirectory();
            var webProjectPath = new[]
            {
                Path.Combine(currentDirectory, "src", "ResortApp.Web"),
                Path.Combine(currentDirectory, "ResortApp.Web"),
                Path.Combine(currentDirectory, "../ResortApp.Web")
            }.FirstOrDefault(Directory.Exists);

            if (webProjectPath is null)
            {
                throw new DirectoryNotFoundException(
                    $"Could not locate ResortApp.Web from the current directory: {currentDirectory}.");
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(webProjectPath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddUserSecrets(Assembly.Load("ResortApp.Web"), optional: true)
                .AddEnvironmentVariables()
                .Build();

            Console.WriteLine($"Configuration path: {webProjectPath}");

            var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
            builder.UseSqlServer(DatabaseConnectionString.Build(configuration));

            return new ApplicationDbContext(builder.Options);
        }
    }
}