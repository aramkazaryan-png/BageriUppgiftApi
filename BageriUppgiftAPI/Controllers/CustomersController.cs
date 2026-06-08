using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BageriUppgiftAPI.Data;
using BageriUppgiftAPI.Entities;

namespace BageriUppgiftAPI.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly BakeryContext _context;

    public CustomersController(BakeryContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult CreateCustomer([FromBody] Customer customer)
    {
        _context.Customers.Add(customer);
        _context.SaveChanges();
        return Ok(customer);
    }

    [HttpGet]
    public IActionResult GetCustomers()
    {
        var result = _context.Customers
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Phone,
                c.Email,
                c.ContactPerson,
                DeliveryAddress = new
                {
                    c.DeliveryStreet,
                    c.DeliveryCity,
                    c.DeliveryZip
                },
                InvoiceAddress = new
                {
                    c.InvoiceStreet,
                    c.InvoiceCity,
                    c.InvoiceZip
                }
            });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult GetCustomer(int id)
    {
        var customer = _context.Customers
            .Include(c => c.Orders)
            .ThenInclude(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefault(c => c.Id == id);

        if (customer == null)
            return NotFound();

        var result = new
        {
            customer.Id,
            customer.Name,
            customer.Phone,
            customer.Email,
            customer.ContactPerson,
            DeliveryAddress = new
            {
                customer.DeliveryStreet,
                customer.DeliveryCity,
                customer.DeliveryZip
            },
            InvoiceAddress = new
            {
                customer.InvoiceStreet,
                customer.InvoiceCity,
                customer.InvoiceZip
            },
            OrderHistory = customer.Orders.Select(o => new
            {
                o.Id,
                o.OrderNumber,
                o.OrderDate,
                Items = o.OrderItems.Select(oi => new
                {
                    oi.Product.Name,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.TotalPrice
                }),
                OrderTotal = o.OrderItems.Sum(oi => oi.TotalPrice)
            })
        };

        return Ok(result);
    }

    [HttpPut("{id}/contactperson")]
    public IActionResult UpdateContactPerson(int id, [FromBody] string contactPerson)
    {
        var customer = _context.Customers.Find(id);

        if (customer == null)
            return NotFound();

        customer.ContactPerson = contactPerson;
        _context.SaveChanges();

        return Ok(new { customer.Id, customer.Name, customer.ContactPerson });
    }

    [HttpGet("{id}/products")]
    public IActionResult GetProductsByCustomer(int id)
    {
        var customer = _context.Customers.Find(id);

        if (customer == null)
            return NotFound();

        var products = _context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Product)
            .Where(oi => oi.Order.CustomerId == id)
            .GroupBy(oi => new { oi.Product.Id, oi.Product.Name, oi.Product.Price })
            .Select(g => new
            {
                g.Key.Id,
                g.Key.Name,
                g.Key.Price,
                TotalQuantityOrdered = g.Sum(oi => oi.Quantity)
            });

        return Ok(products);
    }
}
