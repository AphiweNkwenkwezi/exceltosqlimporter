using ExcelToSqlImporter.Services.Interfaces;
using ExcelToSqlImporter.Services;
using System;
using System.IO;

namespace ExcelToSqlImporter.Infrastructure
{
    public class ImportCoordinator
    {
        private readonly IExcelReaderService _excelReader;
        private readonly ISqlImporterService _sqlImporter;

        public ImportCoordinator(IExcelReaderService excelReader, ISqlImporterService sqlImporter)
        {
            _excelReader = excelReader;
            _sqlImporter = sqlImporter;
        }

        public void ProcessFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine($"Folder not found: {folderPath}");
                return;
            }

            var files = Directory.GetFiles(folderPath, "*.xlsx");
            Console.WriteLine($"Found {files.Length} Excel files.");

            foreach (var file in files)
            {
                try
                {
                    Console.WriteLine($"\nProcessing {Path.GetFileName(file)}...");
                    var visits = _excelReader.ReadFromExcel(file);
                    _sqlImporter.InsertVisits(visits);
                    Console.WriteLine($"Imported {visits.Count} rows from {Path.GetFileName(file)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {Path.GetFileName(file)}: {ex.Message}");
                }
            }

            Console.WriteLine("\nAll files processed successfully!");
        }
    }
}
