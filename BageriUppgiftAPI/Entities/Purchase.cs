namespace BageriUppgiftAPI.Entities;

public class Purchase
{
    public int Id { get; set; }
    public string PurchaseDate { get; set; }

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; }

    public string ArticleNo { get; set; }
    public RawMaterial RawMaterial { get; set; }

    public double QtyKg { get; set; }
    public double PricePerKg { get; set; }
}
