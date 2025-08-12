using Microsoft.AspNetCore.Mvc;
using ProductCatalogService.Models;
using ProductCatalogService.Services;

namespace ProductCatalogService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public ActionResult<List<Product>> Get() => _productService.Get();

    //Get Product by id
    [HttpGet("{id}")]
    public ActionResult<Product> Get(string id)
    {
        var product = _productService.Get(id);
        if (product == null)
            return NotFound();
        return product;
    }

    //Create Product
    [HttpPost]
    public ActionResult<Product> Create(Product product)
    {
        _productService.Create(product);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    //Delete Product
    [HttpDelete("{id}")]
    public ActionResult<Product> Delete(string id)
    {
        var product = _productService.Delete(id);
        if (product == null)
            return NotFound();
        return product;
    }

    //Update Product
    [HttpPut("{id}")]
    public ActionResult Update(string id, Product updatedProduct)
    {
        var existing = _productService.Get(id);
        if (existing == null)
        {
            return NotFound();
        }

        updatedProduct.Id = id; // prevent ID mismatch
        _productService.Update(id, updatedProduct);
        return NoContent();
    }
}