using Microsoft.AspNetCore.Mvc;
using PaginationSample.Interfaces;
using PaginationSample.Models;

namespace PaginationSample.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // GET: api/products?search=keyboard
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetProductModel model)
    {
        // model.Pagination is always non-null due to default value in GetProductModel
        var result = await _service.GetAllAsync_Poc_InMemoryDb(model);

        return Ok(result);
    }

    // GET: api/products/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null) return NotFound();
        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product product)
    {
        var created = await _service.CreateAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/products/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Product product)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();

        product.Id = id; // ensure the ID stays the same
        await _service.UpdateAsync(product);

        return NoContent();
    }

    // DELETE: api/products/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();

        await _service.DeleteAsync(id);
        return NoContent();
    }
}

