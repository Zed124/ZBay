namespace DAL.Entities;
public class Order
{
    public int ID { get; set; }

    public int CustomerID { get; set; }

    public virtual Customer Customer { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();
}