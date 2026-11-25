
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ChemResearchHub.Infrastructure.Persistence;

public class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    private const string WebProjectFile =
        "ChemResearchHub.Web.csproj";

    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var webProjectDirectory = FindWebProjectDirectory();

        var environment =
            Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

        if (string.IsNullOrWhiteSpace(environment))
        {
            environment =
                Environment.GetEnvironmentVariable(
                    "ASPNETCORE_ENVIRONMENT");
        }

        if (string.IsNullOrWhiteSpace(environment))
        {
            environment = "Production";
        }

        var configurationBuilder = new ConfigurationBuilder()
            .SetBasePath(webProjectDirectory)
            .AddJsonFile(
                "appsettings.json",
                optional: false,
                reloadOnChange: false)
            .AddJsonFile(
                $"appsettings.{environment}.json",
                optional: true,
                reloadOnChange: false);
  

        var configuration = configurationBuilder
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");
        }

        var optionsBuilder =
            new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new ApplicationDbContext(
            optionsBuilder.Options);
    }

    private static string FindWebProjectDirectory()
    {
        var directory =
            new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directory != null)
        {
            var currentProjectFile =
                Path.Combine(
                    directory.FullName,
                    WebProjectFile);

            if (File.Exists(currentProjectFile))
            {
                return directory.FullName;
            }

            var nestedWebDirectory =
                Path.Combine(
                    directory.FullName,
                    "ChemResearchHub.Web");

            var nestedProjectFile =
                Path.Combine(
                    nestedWebDirectory,
                    WebProjectFile);

            if (File.Exists(nestedProjectFile))
            {
                return nestedWebDirectory;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Could not locate ChemResearchHub.Web project directory.");
    }
}
