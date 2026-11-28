using M07.WebApp.Domain;

namespace M07.WebApp.Data;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetAsync(int id, CancellationToken cancellationToken = default);

    Task<Product> AddAsync(string name, decimal price, int stock, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, string name, decimal price, int stock, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
