using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BageriUppgiftAPI.Data;

namespace BageriUppgiftAPI.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly BakeryContext _context;

    public InventoryController(BakeryContext context)
    {
        _context = context;
    }


    [HttpGet]
    public IActionResult GetStock()
    {
        var result = _context.Inventories
            .Include(i => i.RawMaterial)
            .OrderBy(i => i.RawMaterial.Name)
            .Select(i => new
            {
                i.RawMaterial.ArticleNo,
                Rawara = i.RawMaterial.Name,
                i.QuantityKg
            });

        return Ok(result);
    }

    [HttpGet("low")]
    public IActionResult GetLowStock(double threshold = 10)
    {
        var result = _context.Inventories
            .Include(i => i.RawMaterial)
            .Where(i => i.QuantityKg < threshold)
            .OrderBy(i => i.QuantityKg)
            .Select(i => new
            {
                i.RawMaterial.ArticleNo,
                Rawara = i.RawMaterial.Name,
                i.QuantityKg,
                Warning = $"Lågt lager! Endast {i.QuantityKg} kg kvar"
            });

        return Ok(result);
    }
}
