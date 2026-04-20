using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BageriUppgiftAPI.Data;
using BageriUppgiftAPI.Entities;

namespace BageriUppgiftAPI.Controllers;

[ApiController]
[Route("api/rawmaterials")]
public class RawMaterialsController : ControllerBase
{
    private readonly BakeryContext _context;

    public RawMaterialsController(BakeryContext context)
    {
        _context = context;
    }


    [HttpGet]
    public IActionResult GetRawMaterials()
    {
        var result = _context.RawMaterials
            .Include(r => r.SupplierSupplies)
            .ThenInclude(ss => ss.Supplier)
            .Include(r => r.Inventory)
            .Select(r => new
            {
                r.ArticleNo,
                r.Name,
                StockKg = r.Inventory != null ? r.Inventory.QuantityKg : 0,
                Suppliers = r.SupplierSupplies.Select(ss => new
                {
                    ss.Supplier.Name,
                    ss.PricePerKg
                })
            });

        return Ok(result);
    }


    [HttpGet("search")]
    public IActionResult Search(string name)
    {
        var result = _context.RawMaterials
            .Include(r => r.SupplierSupplies)
            .ThenInclude(ss => ss.Supplier)
            .Include(r => r.Inventory)
            .Where(r => r.Name.ToLower().Contains(name.ToLower()))
            .Select(r => new
            {
                r.ArticleNo,
                r.Name,
                StockKg = r.Inventory != null ? r.Inventory.QuantityKg : 0,
                Suppliers = r.SupplierSupplies.Select(ss => new
                {
                    ss.Supplier.Name,
                    ss.PricePerKg
                })
            });

        return Ok(result);
    }


    [HttpPost]
    public IActionResult CreateRawMaterial([FromBody] RawMaterial rawMaterial)
    {
        _context.RawMaterials.Add(rawMaterial);
        _context.SaveChanges();
        return Ok(rawMaterial);
    }
}
