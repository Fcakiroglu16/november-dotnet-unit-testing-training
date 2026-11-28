using M07.WebApp.Data;
using Microsoft.AspNetCore.Http.HttpResults;

namespace M07.WebApp.Endpoints;

public sealed record StockResponse(int ProductId, int Available, bool IsLow);

public static class StockEndpoints
{
    public const int LowStockThreshold = 5;

    public static void MapStockEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/stock/{id:int}", GetStockAsync).WithName("GetStock");
    }

    public static async Task<Results<Ok<StockResponse>, NotFound>> GetStockAsync(
        int id,
        IProductRepository repository,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetAsync(id, cancellationToken);

        if (product is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(
            new StockResponse(product.Id, product.Stock, product.Stock < LowStockThreshold));
    }
}
