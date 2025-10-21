using ExcelDataReader;
using ExcelToSqlImporter.Models;
using ExcelToSqlImporter.Services.Interfaces;
using System.Data;

namespace ExcelToSqlImporter.Services
{
    public class ExcelReaderService : IExcelReaderService
    {
        public List<SchoolVisit> ReadFromExcel(string filePath)
        {
            var visits = new List<SchoolVisit>();

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
            using var reader = ExcelReaderFactory.CreateReader(stream);

            var result = reader.AsDataSet(new ExcelDataSetConfiguration
            {
                ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
            });

            foreach (DataTable sheet in result.Tables)
            {
                foreach (DataRow row in sheet.Rows)
                {
                    visits.Add(new SchoolVisit
                    {
                        Emis = row["emis"]?.ToString(),
                        Cmc = row["cmc"]?.ToString(),
                        District = row["district"]?.ToString(),
                        TicketNumber = row["Ticket number"]?.ToString(),
                        CreatedDate = DateTime.TryParse(row["Created Date"]?.ToString(), out var cd) ? cd : null,
                        CreatedTime = GetTimeValue(row["Created Time"]),
                        Category = row["Category"]?.ToString(),
                        Subcategory = row["Subcategory"]?.ToString()
                    });
                }
            }

            return visits;
        }

        private static TimeSpan? GetTimeValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            try
            {
                // Case 1: Excel numeric time (fraction of a day)
                if (value is double d)
                    return TimeSpan.FromDays(d);

                // Case 2: Already a TimeSpan-like string ("09:00:00")
                if (TimeSpan.TryParse(value.ToString(), out var t))
                    return t;

                // Case 3: Full datetime string ("2024/06/04 09:00:00")
                if (DateTime.TryParse(value.ToString(), out var dt))
                    return dt.TimeOfDay;

                return null;
            }
            catch
            {
                // Return null if any conversion fails silently
                return null;
            }
        }
    }
}
