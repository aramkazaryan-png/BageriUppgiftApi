namespace BageriUppgiftAPI.Entities;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; }
    public string OrderDate { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; }

    public List<OrderItem> OrderItems { get; set; }
}
