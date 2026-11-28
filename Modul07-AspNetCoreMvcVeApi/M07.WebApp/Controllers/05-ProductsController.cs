using M07.WebApp.Data;
using M07.WebApp.Domain;
using M07.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace M07.WebApp.Controllers;

public sealed class ProductsController(IProductRepository repository) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var products = await repository.ListAsync(cancellationToken);

        var model = products
            .Select(p => new ProductViewModel(p.Id, p.Name, p.Price, p.Stock))
            .ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var product = await repository.GetAsync(id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        return View(new ProductViewModel(product.Id, product.Name, product.Price, product.Stock));
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateProductRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        if (!PricingRules.CanChangePrice(currentPrice: 0m, request.Price, out var reason))
        {
            ModelState.AddModelError(nameof(request.Price), reason!);
            return View(request);
        }

        var created = await repository.AddAsync(request.Name, request.Price, request.Stock, cancellationToken);

        TempData["Success"] = $"'{created.Name}' eklendi.";

        return RedirectToAction(nameof(Details), new { id = created.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var product = await repository.GetAsync(id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        return View(new UpdateProductRequest
        {
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var product = await repository.GetAsync(id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        if (!PricingRules.CanChangePrice(product.Price, request.Price, out var reason))
        {
            ModelState.AddModelError(nameof(request.Price), reason!);
            return View(request);
        }

        // Okuma ile yazma arasında ürün silinmiş olabilir (eşzamanlılık).
        var updated = await repository.UpdateAsync(id, request.Name, request.Price, request.Stock, cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = $"'{request.Name}' güncellendi.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        TempData["Success"] = "Ürün silindi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AdminPanel()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Challenge();
        }

        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return View(model: User.Identity.Name);
    }
}
