using BageriUppgiftAPI.Entities;

namespace BageriUppgiftAPI.Data;

public static class SeedData
{
    public static void Initialize(BakeryContext context)
    {
        if (context.Suppliers.Any()) return;

        var s1 = new Supplier { Name = "BageriLeverantor AB", Address = "Storgatan 1", ContactPerson = "Anna Svensson", Phone = "070-1112223", Email = "anna@leverantor.se" };
        var s2 = new Supplier { Name = "KvalitetsRaw Ltd", Address = "Industriområdet 3", ContactPerson = "Erik Karlsson", Phone = "070-3334445", Email = "erik@kvalitet.se" };
        var s3 = new Supplier { Name = "GrossistKungen", Address = "Lagervägen 5", ContactPerson = "Maja Lind", Phone = "070-5556667", Email = "maja@grossist.se" };

        context.Suppliers.AddRange(s1, s2, s3);

        var rm1 = new RawMaterial { ArticleNo = "RM001", Name = "Vetemjöl" };
        var rm2 = new RawMaterial { ArticleNo = "RM002", Name = "Socker" };
        var rm3 = new RawMaterial { ArticleNo = "RM003", Name = "Smör" };
        var rm4 = new RawMaterial { ArticleNo = "RM004", Name = "Jäst" };
        var rm5 = new RawMaterial { ArticleNo = "RM005", Name = "Mjölk" };

        context.RawMaterials.AddRange(rm1, rm2, rm3, rm4, rm5);

        context.SupplierSupplies.AddRange(
            new SupplierSupply { Supplier = s1, RawMaterial = rm1, PricePerKg = 8.50 },
            new SupplierSupply { Supplier = s1, RawMaterial = rm2, PricePerKg = 10.00 },
            new SupplierSupply { Supplier = s1, RawMaterial = rm4, PricePerKg = 25.00 },
            new SupplierSupply { Supplier = s2, RawMaterial = rm1, PricePerKg = 8.00 },
            new SupplierSupply { Supplier = s2, RawMaterial = rm3, PricePerKg = 60.00 },
            new SupplierSupply { Supplier = s3, RawMaterial = rm2, PricePerKg = 9.50 },
            new SupplierSupply { Supplier = s3, RawMaterial = rm5, PricePerKg = 6.00 }
        );

        var p1 = new Product { Name = "Kanelbulle", Description = "Saftig kanelbulle", Price = 15.00m, WeightGrams = 120, PackSize = 6, BestBefore = "2025-11-17", ManufacturingDate = "2025-11-10" };
        var p2 = new Product { Name = "Lantbröd", Description = "Stort lantbröd", Price = 49.00m, WeightGrams = 800, PackSize = 1, BestBefore = "2025-11-15", ManufacturingDate = "2025-11-10" };
        var p3 = new Product { Name = "Smörkaka", Description = "Kaka med rikligt smör", Price = 35.00m, WeightGrams = 400, PackSize = 1, BestBefore = "2025-11-20", ManufacturingDate = "2025-11-10" };
        var p4 = new Product { Name = "Semlor 2-pack", Description = "Klassiska semlor", Price = 45.00m, WeightGrams = 200, PackSize = 2, BestBefore = "2025-11-13", ManufacturingDate = "2025-11-11" };

        context.Products.AddRange(p1, p2, p3, p4);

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

        context.Purchases.AddRange(
            new Purchase { PurchaseDate = "2025-11-10", Supplier = s1, RawMaterial = rm1, QtyKg = 50, PricePerKg = 8.5 },
            new Purchase { PurchaseDate = "2025-11-11", Supplier = s2, RawMaterial = rm3, QtyKg = 10, PricePerKg = 60 },
            new Purchase { PurchaseDate = "2025-11-11", Supplier = s3, RawMaterial = rm5, QtyKg = 20, PricePerKg = 6 },
            new Purchase { PurchaseDate = "2025-11-12", Supplier = s3, RawMaterial = rm2, QtyKg = 30, PricePerKg = 9.5 }
        );

        context.Inventories.AddRange(
            new Inventory { RawMaterial = rm1, QuantityKg = 50 },
            new Inventory { RawMaterial = rm2, QuantityKg = 30 },
            new Inventory { RawMaterial = rm3, QuantityKg = 10 },
            new Inventory { RawMaterial = rm5, QuantityKg = 20 }
        );

        var c1 = new Customer
        {
            Name = "ICA Supermarket Centrum",
            Phone = "040-1112233",
            Email = "inkop@ica-centrum.se",
            ContactPerson = "Lars Pettersson",
            DeliveryStreet = "Stortorget 1",
            DeliveryCity = "Malmö",
            DeliveryZip = "211 22",
            InvoiceStreet = "Stortorget 1",
            InvoiceCity = "Malmö",
            InvoiceZip = "211 22"
        };
        var c2 = new Customer
        {
            Name = "Coop Limhamn",
            Phone = "040-9998877",
            Email = "bestallning@coop-limhamn.se",
            ContactPerson = "Ingrid Holm",
            DeliveryStreet = "Limhamnsvägen 10",
            DeliveryCity = "Malmö",
            DeliveryZip = "216 16",
            InvoiceStreet = "Box 200",
            InvoiceCity = "Malmö",
            InvoiceZip = "200 10"
        };
        var c3 = new Customer
        {
            Name = "Willys Husie",
            Phone = "040-5544332",
            Email = "inkop@willys-husie.se",
            ContactPerson = "Thomas Berg",
            DeliveryStreet = "Husievägen 5",
            DeliveryCity = "Malmö",
            DeliveryZip = "212 36",
            InvoiceStreet = "Husievägen 5",
            InvoiceCity = "Malmö",
            InvoiceZip = "212 36"
        };

        context.Customers.AddRange(c1, c2, c3);
        context.SaveChanges();

        var o1 = new Order { OrderNumber = "ORD-000001", OrderDate = "2025-11-10", Customer = c1 };
        var o2 = new Order { OrderNumber = "ORD-000002", OrderDate = "2025-11-11", Customer = c2 };
        var o3 = new Order { OrderNumber = "ORD-000003", OrderDate = "2025-11-12", Customer = c1 };

        context.Orders.AddRange(o1, o2, o3);

        context.OrderItems.AddRange(
            new OrderItem { Order = o1, Product = p1, Quantity = 10, UnitPrice = p1.Price, TotalPrice = 10 * p1.Price },
            new OrderItem { Order = o1, Product = p2, Quantity = 5, UnitPrice = p2.Price, TotalPrice = 5 * p2.Price },
            new OrderItem { Order = o2, Product = p3, Quantity = 8, UnitPrice = p3.Price, TotalPrice = 8 * p3.Price },
            new OrderItem { Order = o2, Product = p4, Quantity = 20, UnitPrice = p4.Price, TotalPrice = 20 * p4.Price },
            new OrderItem { Order = o3, Product = p1, Quantity = 15, UnitPrice = p1.Price, TotalPrice = 15 * p1.Price }
        );

        context.SaveChanges();
    }
}