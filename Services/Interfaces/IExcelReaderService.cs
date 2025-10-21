using ExcelToSqlImporter.Models;

namespace ExcelToSqlImporter.Services.Interfaces
{
    public interface IExcelReaderService
    {
        List<SchoolVisit> ReadFromExcel(string filePath);
    }
}
