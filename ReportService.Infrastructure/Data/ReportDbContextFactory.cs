using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ReportService.Infrastructure.Data;

public class ReportDbContextFactory : IDesignTimeDbContextFactory<ReportDbContext>
{
    public ReportDbContext CreateDbContext(string[] args)
    {
        // Go from Infrastructure/ReportService.Infrastructure -> up one -> into ReportService (the API)
        var apiProjectPath = Path.GetFullPath(
            Path.Combine(Directory.GetCurrentDirectory(), @"..\ReportService")
        );

        var appSettingsPath = Path.Combine(apiProjectPath, "appsettings.json");
        if (!File.Exists(appSettingsPath))
            throw new FileNotFoundException($"Could not find 'appsettings.json' at: {appSettingsPath}");

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiProjectPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        // Your appsettings uses "Default"; still try "DefaultConnection" just in case
        var connectionString =
            configuration.GetConnectionString("Default") ??
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("No SQL Server connection string found (tried 'Default' and 'DefaultConnection').");

        var optionsBuilder = new DbContextOptionsBuilder<ReportDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new ReportDbContext(optionsBuilder.Options);
    }
}