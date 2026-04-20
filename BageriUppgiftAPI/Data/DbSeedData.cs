using BageriUppgiftAPI.Entities;

namespace BageriUppgiftAPI.Data;

public static class SeedData
{
    public static void Initialize(BakeryContext context)
    {
        if (context.Suppliers.Any()) return;

        // ── Suppliers ──────────────────────────────────────
        var s1 = new Supplier { Name = "BageriLeverantor AB", Address = "Storgatan 1",     ContactPerson = "Anna Svensson", Phone = "070-1112223", Email = "anna@leverantor.se" };
        var s2 = new Supplier { Name = "KvalitetsRaw Ltd",    Address = "Industriområdet 3", ContactPerson = "Erik Karlsson",  Phone = "070-3334445", Email = "erik@kvalitet.se" };
        var s3 = new Supplier { Name = "GrossistKungen",       Address = "Lagervägen 5",    ContactPerson = "Maja Lind",      Phone = "070-5556667", Email = "maja@grossist.se" };

        context.Suppliers.AddRange(s1, s2, s3);

        // ── Raw materials ──────────────────────────────────
        var rm1 = new RawMaterial { ArticleNo = "RM001", Name = "Vetemjöl" };
        var rm2 = new RawMaterial { ArticleNo = "RM002", Name = "Socker" };
        var rm3 = new RawMaterial { ArticleNo = "RM003", Name = "Smör" };
        var rm4 = new RawMaterial { ArticleNo = "RM004", Name = "Jäst" };
        var rm5 = new RawMaterial { ArticleNo = "RM005", Name = "Mjölk" };

        context.RawMaterials.AddRange(rm1, rm2, rm3, rm4, rm5);

        // ── SupplierSupply ─────────────────────────────────
        context.SupplierSupplies.AddRange(
            new SupplierSupply { Supplier = s1, RawMaterial = rm1, PricePerKg = 8.50 },
            new SupplierSupply { Supplier = s1, RawMaterial = rm2, PricePerKg = 10.00 },
            new SupplierSupply { Supplier = s1, RawMaterial = rm4, PricePerKg = 25.00 },
            new SupplierSupply { Supplier = s2, RawMaterial = rm1, PricePerKg = 8.00 },
            new SupplierSupply { Supplier = s2, RawMaterial = rm3, PricePerKg = 60.00 },
            new SupplierSupply { Supplier = s3, RawMaterial = rm2, PricePerKg = 9.50 },
            new SupplierSupply { Supplier = s3, RawMaterial = rm5, PricePerKg = 6.00 }
        );

        // ── Products ───────────────────────────────────────
        var p1 = new Product { Name = "Kanelbulle", Description = "Saftig kanelbulle" };
        var p2 = new Product { Name = "Lantbröd",   Description = "Stort lantbröd" };
        var p3 = new Product { Name = "Smörkaka",   Description = "Kaka med rikligt smör" };

        context.Products.AddRange(p1, p2, p3);

        // ── RecipeIngredients ──────────────────────────────
        context.RecipeIngredients.AddRange(
            new RecipeIngredient { Product = p1, RawMaterial = rm1, QtyKg = 0.25 },
            new RecipeIngredient { Product = p1, RawMaterial = rm2, QtyKg = 0.05 },
            new RecipeIngredient { Product = p1, RawMaterial = rm4, QtyKg = 0.02 },
            new RecipeIngredient { Product = p1, RawMaterial = rm5, QtyKg = 0.10 },
            new RecipeIngredient { Product = p2, RawMaterial = rm1, QtyKg = 1.20 },
            new RecipeIngredient { Product = p2, RawMaterial = rm4, QtyKg = 0.03 },
            new RecipeIngredient { Product = p3, RawMaterial = rm1, QtyKg = 0.40 },
            new RecipeIngredient { Product = p3, RawMaterial = rm3, QtyKg = 0.20 },
            new RecipeIngredient { Product = p3, RawMaterial = rm2, QtyKg = 0.08 }
        );

        // ── Purchases (triggers inventory update manually in code) ──
        var purchases = new List<Purchase>
        {
            new Purchase { PurchaseDate = "2025-11-10", Supplier = s1, RawMaterial = rm1, QtyKg = 50, PricePerKg = 8.5 },
            new Purchase { PurchaseDate = "2025-11-11", Supplier = s2, RawMaterial = rm3, QtyKg = 10, PricePerKg = 60 },
            new Purchase { PurchaseDate = "2025-11-11", Supplier = s3, RawMaterial = rm5, QtyKg = 20, PricePerKg = 6 },
            new Purchase { PurchaseDate = "2025-11-12", Supplier = s3, RawMaterial = rm2, QtyKg = 30, PricePerKg = 9.5 }
        };

        context.Purchases.AddRange(purchases);

        // ── Inventory (based on purchase totals) ──────────
        context.Inventories.AddRange(
            new Inventory { RawMaterial = rm1, QuantityKg = 50 },
            new Inventory { RawMaterial = rm2, QuantityKg = 30 },
            new Inventory { RawMaterial = rm3, QuantityKg = 10 },
            new Inventory { RawMaterial = rm5, QuantityKg = 20 }
        );

        context.SaveChanges();
    }
}
