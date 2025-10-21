using ExcelToSqlImporter.Services.Interfaces;

namespace ExcelToSqlImporter.Infrastructure
{
    public class FolderWatcher : IDisposable
    {
        private readonly FileSystemWatcher _watcher;
        private readonly IExcelReaderService _excelReader;
        private readonly ISqlImporterService _sqlImporter;

        public FolderWatcher(string folderPath, IExcelReaderService excelReader, ISqlImporterService sqlImporter)
        {
            _excelReader = excelReader;
            _sqlImporter = sqlImporter;

            _watcher = new FileSystemWatcher(folderPath, "*.xlsx")
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.CreationTime,
                EnableRaisingEvents = true
            };

            _watcher.Created += OnFileCreated;

            Console.WriteLine($"Watching folder: {folderPath}");
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            try
            {
                // Delay slightly to ensure file is not still being written
                System.Threading.Thread.Sleep(1500);

                Console.WriteLine($"\nNew file detected: {e.Name}");
                var visits = _excelReader.ReadFromExcel(e.FullPath);
                _sqlImporter.InsertVisits(visits);
                Console.WriteLine($"Imported {visits.Count} rows from {e.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {e.Name}: {ex.Message}");
            }
        }

        public void Dispose() => _watcher?.Dispose();
    }
}
