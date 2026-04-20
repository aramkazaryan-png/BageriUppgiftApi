namespace BageriUppgiftAPI.Entities;

public class RawMaterial
{
    public string ArticleNo { get; set; }
    public string Name { get; set; }

    public List<SupplierSupply> SupplierSupplies { get; set; }
    public List<RecipeIngredient> RecipeIngredients { get; set; }
    public Inventory Inventory { get; set; }
    public List<Purchase> Purchases { get; set; }
}
