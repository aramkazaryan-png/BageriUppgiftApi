using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BageriUppgiftAPI.Data;
using BageriUppgiftAPI.Entities;

namespace BageriUppgiftAPI.Controllers;

[ApiController]
[Route("api/purchases")]
public class PurchasesController : ControllerBase
{
    private readonly BakeryContext _context;

    public PurchasesController(BakeryContext context)
    {
        _context = context;
    }


    [HttpGet]
    public IActionResult GetPurchases()
    {
        var result = _context.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.RawMaterial)
            .OrderByDescending(p => p.PurchaseDate)
            .Select(p => new
            {
                p.Id,
                p.PurchaseDate,
                Supplier = p.Supplier.Name,
                RawMaterial = p.RawMaterial.Name,
                p.RawMaterial.ArticleNo,
                p.QtyKg,
                p.PricePerKg,
                TotalCost = p.QtyKg * p.PricePerKg
            });

        return Ok(result);
    }


    [HttpPost]
    public IActionResult CreatePurchase([FromBody] Purchase purchase)
    {

        var supply = _context.SupplierSupplies
            .FirstOrDefault(ss => ss.SupplierId == purchase.SupplierId
                               && ss.ArticleNo == purchase.ArticleNo);

        if (supply == null)
            return BadRequest("Leverantören erbjuder inte denna råvara.");

        purchase.PurchaseDate = DateTime.Today.ToString("yyyy-MM-dd");
        _context.Purchases.Add(purchase);


        var inventory = _context.Inventories
            .FirstOrDefault(i => i.ArticleNo == purchase.ArticleNo);

        if (inventory != null)
        {
            inventory.QuantityKg += purchase.QtyKg;
        }
        else
        {
            _context.Inventories.Add(new Inventory
            {
                ArticleNo = purchase.ArticleNo,
                QuantityKg = purchase.QtyKg
            });
        }

        _context.SaveChanges();
        return Ok(new { Message = "Inköp registrerat och lager uppdaterat.", purchase.Id });
    }
}
