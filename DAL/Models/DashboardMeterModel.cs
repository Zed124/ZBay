namespace DAL.Models;

    public class DashboardMeterModel
    {
        public string Key { get; set; }
        public string Title { get; set; }
        public decimal Value { get; set; }
        public string Suffix { get; set; }
        public string Color { get; set; }
    }
