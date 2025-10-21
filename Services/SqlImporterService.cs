using ExcelToSqlImporter.Models;
using ExcelToSqlImporter.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace ExcelToSqlImporter.Services
{
    public class SqlImporterService : ISqlImporterService
    {
        private readonly string _connectionString;

        public SqlImporterService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void InsertVisits(IEnumerable<SchoolVisit> visits)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            const string query = @"
                INSERT INTO SchoolVisits 
                (Emis, Cmc, District, TicketNumber, CreatedDate, CreatedTime, Category, Subcategory)
                VALUES (@Emis, @Cmc, @District, @TicketNumber, @CreatedDate, @CreatedTime, @Category, @Subcategory)";

            foreach (var v in visits)
            {
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Emis", v.Emis ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Cmc", v.Cmc ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@District", v.District ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TicketNumber", v.TicketNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedDate", v.CreatedDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedTime", v.CreatedTime ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", v.Category ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Subcategory", v.Subcategory ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
