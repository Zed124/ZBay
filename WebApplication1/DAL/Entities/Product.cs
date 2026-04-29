namespace WebApplication1.DAL.Entities
{
    public class Product
    {
        public int Product_ID { get; set; }
        public string Product_Name { get; set; }
        public string Product_Type { get; set; }
        public int Quantity { get; set; }
        public DateTime Production_Date { get; set; }
        public DateTime Expiration_Date { get; set; }

    }
}
