namespace BageriUppgiftAPI.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string ContactPerson { get; set; }

    public string DeliveryStreet { get; set; }
    public string DeliveryCity { get; set; }
    public string DeliveryZip { get; set; }

    public string InvoiceStreet { get; set; }
    public string InvoiceCity { get; set; }
    public string InvoiceZip { get; set; }

    public List<Order> Orders { get; set; }
}