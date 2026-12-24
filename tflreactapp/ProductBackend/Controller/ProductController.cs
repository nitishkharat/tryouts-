

using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ProductBackend.Models;

namespace ProductBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        string path = Path.Combine("Data", "productData.json");

        string json = System.IO.File.ReadAllText(path);

        List<Product>? products = JsonSerializer.Deserialize<List<Product>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return Ok(products);
    }
}
