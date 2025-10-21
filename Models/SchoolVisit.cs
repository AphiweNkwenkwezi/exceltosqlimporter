namespace ExcelToSqlImporter.Models
{
    public class SchoolVisit
    {
        public string Emis { get; set; }
        public string Cmc { get; set; }
        public string District { get; set; }
        public string TicketNumber { get; set; }
        public DateTime? CreatedDate { get; set; }
        public TimeSpan? CreatedTime { get; set; }
        public string Category { get; set; }
        public string Subcategory { get; set; }
    }
}
