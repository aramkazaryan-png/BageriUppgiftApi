using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BageriUppgiftAPI.Data;
using BageriUppgiftAPI.Entities;

namespace BageriUppgiftAPI.Controllers;

[ApiController]
[Route("api/suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly BakeryContext _context;

    public SuppliersController(BakeryContext context)
    {
        _context = context;
    }


    [HttpGet]
    public IActionResult GetSuppliers()
    {
        var result = _context.Suppliers
            .Include(s => s.SupplierSupplies)
            .ThenInclude(ss => ss.RawMaterial)
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Address,
                s.ContactPerson,
                s.Phone,
                s.Email,
                RawMaterials = s.SupplierSupplies.Select(ss => new
                {
                    ss.RawMaterial.ArticleNo,
                    ss.RawMaterial.Name,
                    ss.PricePerKg
                })
            });

        return Ok(result);
    }


    [HttpGet("search")]
    public IActionResult Search(string name)
    {
        var result = _context.Suppliers
            .Include(s => s.SupplierSupplies)
            .ThenInclude(ss => ss.RawMaterial)
            .Where(s => s.Name.ToLower().Contains(name.ToLower()))
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Address,
                s.ContactPerson,
                RawMaterials = s.SupplierSupplies.Select(ss => new
                {
                    ss.RawMaterial.ArticleNo,
                    ss.RawMaterial.Name,
                    ss.PricePerKg
                })
            });

        return Ok(result);
    }


    [HttpPost("{supplierId}/rawmaterials")]
    public IActionResult AddRawMaterial(int supplierId, [FromBody] SupplierSupply supply)
    {
        supply.SupplierId = supplierId;
        _context.SupplierSupplies.Add(supply);
        _context.SaveChanges();
        return Ok();
    }


    [HttpPut("{supplierId}/rawmaterials/{articleNo}")]
    public IActionResult UpdatePrice(int supplierId, string articleNo, [FromBody] double price)
    {
        var supply = _context.SupplierSupplies
            .FirstOrDefault(ss => ss.SupplierId == supplierId && ss.ArticleNo == articleNo);

        if (supply == null) return NotFound();

        supply.PricePerKg = price;
        _context.SaveChanges();
        return Ok();
    }
}
