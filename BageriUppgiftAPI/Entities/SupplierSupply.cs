namespace BageriUppgiftAPI.Entities;

public class SupplierSupply
{
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; }

    public string ArticleNo { get; set; }
    public RawMaterial RawMaterial { get; set; }

    public double PricePerKg { get; set; }
}
