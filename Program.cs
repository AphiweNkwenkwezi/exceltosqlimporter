using ExcelToSqlImporter.Services.Interfaces;
using ExcelToSqlImporter.Infrastructure;
using ExcelToSqlImporter.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("=== Excel to SQL Importer ===");

        // ✅ Build the Host and ensure config file is found
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        // Explicitly set base path for appsettings.json to ensure it finds the file at runtime
        builder.Configuration
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        var config = builder.Configuration.GetSection("AppSettings");

        // Register dependencies
        builder.Services.AddSingleton<IExcelReaderService, ExcelReaderService>();
        builder.Services.AddSingleton<ISqlImporterService>(sp =>
            new SqlImporterService(config["SqlConnection"]));
        builder.Services.AddSingleton<ImportCoordinator>();

        using var host = builder.Build();

        // Resolve coordinator
        var coordinator = host.Services.GetRequiredService<ImportCoordinator>();
        string folderPath = config["FolderPath"];

        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
        {
            Console.WriteLine($"❌ Invalid folder path in appsettings.json: {folderPath}");
            return;
        }

        // 1️⃣ Initial import of existing files
        coordinator.ProcessFolder(folderPath);

        // 2️⃣ Start watching for new files (auto-import when added)
        using var watcher = new FolderWatcher(
            folderPath,
            host.Services.GetRequiredService<IExcelReaderService>(),
            host.Services.GetRequiredService<ISqlImporterService>()
        );

        Console.WriteLine("\n👀 Watching for new Excel files... Press Ctrl+C to exit.");

        // Keep app running to watch continuously
        await Task.Delay(-1);
    }
}