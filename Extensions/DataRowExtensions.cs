using ExcelToSqlImporter.Models;
using System.Data;

namespace ExcelToSqlImporter.Extensions
{
    public static class DataRowExtensions
    {
        public static SchoolVisit? ToSchoolVisit(this DataRow row)
        {
            try
            {
                return new SchoolVisit
                {
                    Emis = row["Emis"]?.ToString()?.Trim(),
                    Cmc = row["CMC"]?.ToString()?.Trim(),
                    District = row["District"]?.ToString()?.Trim(),
                    TicketNumber = (row.Table.Columns.Contains("Unique")
                        ? row["Unique"]
                        : row["Ticket number"])?.ToString()?.Trim(),
                    CreatedDate = DateTime.TryParse(row["Created Date"]?.ToString(), out var cd) ? cd : null,
                    CreatedTime = GetTimeValue(row["Created Time"]),
                    Category = row["Category"]?.ToString()?.Trim(),
                    Subcategory = row["Subcategory"]?.ToString()?.Trim()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Failed to parse row: {ex.Message}");
                return null;
            }
        }

        private static TimeSpan? GetTimeValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            try
            {
                if (value is double d)
                    return TimeSpan.FromDays(d); // Excel stores time as fraction of a day

                if (TimeSpan.TryParse(value.ToString(), out var t))
                    return t;

                if (DateTime.TryParse(value.ToString(), out var dt))
                    return dt.TimeOfDay;

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}
