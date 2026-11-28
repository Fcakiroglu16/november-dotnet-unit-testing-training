using M07.WebApp.Data;
using M07.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace M07.WebApp.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsApiController(IProductRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductViewModel>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await repository.ListAsync(cancellationToken);

        return Ok(products.Select(p => new ProductViewModel(p.Id, p.Name, p.Price, p.Stock)).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductViewModel>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await repository.GetAsync(id, cancellationToken);

        return product is null
            ? NotFound()
            : Ok(new ProductViewModel(product.Id, product.Name, product.Price, product.Stock));
    }

    [HttpPost]
    public async Task<ActionResult<ProductViewModel>> Create(
        CreateProductRequest request, CancellationToken cancellationToken)
    {
        if (request.Price <= 0)
        {
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]> { [nameof(request.Price)] = ["Fiyat pozitif olmalıdır."] }));
        }

        var created = await repository.AddAsync(request.Name, request.Price, request.Stock, cancellationToken);

        var model = new ProductViewModel(created.Id, created.Name, created.Price, created.Stock);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, model);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var updated = await repository.UpdateAsync(
            id, request.Name, request.Price, request.Stock, cancellationToken);

        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
