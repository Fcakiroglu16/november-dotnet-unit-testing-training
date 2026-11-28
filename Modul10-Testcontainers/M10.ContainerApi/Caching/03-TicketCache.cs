using System.Text.Json;
using M10.ContainerApi.Domain;
using StackExchange.Redis;

namespace M10.ContainerApi.Caching;

public interface ITicketCache
{
    Task<Ticket?> GetAsync(string reference, CancellationToken cancellationToken = default);

    Task SetAsync(Ticket ticket, TimeSpan ttl, CancellationToken cancellationToken = default);

    Task<bool> RemoveAsync(string reference, CancellationToken cancellationToken = default);
}

public sealed class RedisTicketCache(IConnectionMultiplexer connection) : ITicketCache
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static string KeyFor(string reference) => $"ticket:{reference}";

    public async Task<Ticket?> GetAsync(string reference, CancellationToken cancellationToken = default)
    {
        var value = await connection.GetDatabase().StringGetAsync(KeyFor(reference));

        return value.IsNullOrEmpty
            ? null
            : JsonSerializer.Deserialize<Ticket>((string)value!, JsonOptions);
    }

    public Task SetAsync(Ticket ticket, TimeSpan ttl, CancellationToken cancellationToken = default) =>
        connection.GetDatabase().StringSetAsync(
            KeyFor(ticket.Reference),
            JsonSerializer.Serialize(ticket, JsonOptions),
            ttl);

    public Task<bool> RemoveAsync(string reference, CancellationToken cancellationToken = default) =>
        connection.GetDatabase().KeyDeleteAsync(KeyFor(reference));
}
