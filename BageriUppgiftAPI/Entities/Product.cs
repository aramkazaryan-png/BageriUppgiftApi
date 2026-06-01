namespace BageriUppgiftAPI.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public double WeightGrams { get; set; }
    public int PackSize { get; set; }
    public string BestBefore { get; set; }
    public string ManufacturingDate { get; set; }

    public List<RecipeIngredient> RecipeIngredients { get; set; }
    public List<OrderItem> OrderItems { get; set; }
}