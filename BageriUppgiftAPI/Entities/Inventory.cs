namespace BageriUppgiftAPI.Entities;

public class Inventory
{
    public string ArticleNo { get; set; }
    public RawMaterial RawMaterial { get; set; }

    public double QuantityKg { get; set; }
}
