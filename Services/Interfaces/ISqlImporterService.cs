using ExcelToSqlImporter.Models;

namespace ExcelToSqlImporter.Services.Interfaces
{
    public interface ISqlImporterService
    {
        void InsertVisits(IEnumerable<SchoolVisit> visits);
    }
}
