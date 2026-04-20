using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BageriUppgiftAPI.Data;
using BageriUppgiftAPI.Entities;

namespace BageriUppgiftAPI.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly BakeryContext _context;

    public ProductsController(BakeryContext context)
    {
        _context = context;
    }


    [HttpGet]
    public IActionResult GetProducts()
    {
        var result = _context.Products
            .Include(p => p.RecipeIngredients)
            .ThenInclude(ri => ri.RawMaterial)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                Recipe = p.RecipeIngredients.Select(ri => new
                {
                    ri.RawMaterial.ArticleNo,
                    ri.RawMaterial.Name,
                    ri.QtyKg
                })
            });

        return Ok(result);
    }


    [HttpGet("search")]
    public IActionResult Search(string name)
    {
        var result = _context.Products
            .Include(p => p.RecipeIngredients)
            .ThenInclude(ri => ri.RawMaterial)
            .Where(p => p.Name.ToLower().Contains(name.ToLower()))
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                Recipe = p.RecipeIngredients.Select(ri => new
                {
                    ri.RawMaterial.ArticleNo,
                    ri.RawMaterial.Name,
                    ri.QtyKg
                })
            });

        return Ok(result);
    }


    [HttpPost]
    public IActionResult CreateProduct([FromBody] Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
        return Ok(product);
    }


    [HttpPost("{productId}/ingredients")]
    public IActionResult AddIngredient(int productId, [FromBody] RecipeIngredient ingredient)
    {
        ingredient.ProductId = productId;
        _context.RecipeIngredients.Add(ingredient);
        _context.SaveChanges();
        return Ok();
    }
}
