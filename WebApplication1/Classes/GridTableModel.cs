namespace WebApplication1.Classes
{
    public class GridTableModel
    {
        public string? Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 15;

        public string ColumnName { get; set; } = "";

        public bool IsAsc { get; set; } = true;
    }
}
