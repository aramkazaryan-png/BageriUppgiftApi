namespace BageriUppgiftAPI.Entities;

public class RecipeIngredient
{
    public int ProductId { get; set; }
    public Product Product { get; set; }

    public string ArticleNo { get; set; }
    public RawMaterial RawMaterial { get; set; }

    public double QtyKg { get; set; }
}
