using M09.IntegrationApi.Data;
using Microsoft.EntityFrameworkCore;

namespace M09.IntegrationApi.Background;

/// <summary>Tek bir temizlik iterasyonu; arka plan döngüsünden bağımsızdır.</summary>
public interface IReservationCleaner
{
    /// <summary>Süresi dolan ayırmaları siler ve silinen kayıt sayısını döner.</summary>
    Task<int> CleanAsync(CancellationToken cancellationToken);
}

public sealed class ExpiredReservationCleaner(AppDbContext db, TimeProvider timeProvider) : IReservationCleaner
{
    public Task<int> CleanAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        // ExpiresAtUtc == now olan ayırma da süresi dolmuş sayılır.
        return db.Reservations
            .Where(r => r.ExpiresAtUtc <= now)
            .ExecuteDeleteAsync(cancellationToken);
    }
}

/// <summary>Son temizlik çalışmalarını <c>GET /health/reservation-cleanup</c> üzerinden gözlemlenebilir kılar.</summary>
public sealed class ReservationCleanupStatus
{
    private int _completedRuns;

    public int CompletedRuns => Volatile.Read(ref _completedRuns);

    public int LastRemovedCount { get; private set; }

    public DateTimeOffset? LastRunAtUtc { get; private set; }

    public void RecordRun(int removedCount, DateTimeOffset runAtUtc)
    {
        LastRemovedCount = removedCount;
        LastRunAtUtc = runAtUtc;
        Interlocked.Increment(ref _completedRuns); // en son: okuyan taraf tutarlı veriyi görsün
    }
}

public sealed record ReservationCleanupStatusResponse(int CompletedRuns, int LastRemovedCount, DateTimeOffset? LastRunAtUtc);

public sealed class ReservationCleanupService(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    ReservationCleanupStatus status,
    ILogger<ReservationCleanupService> logger) : BackgroundService
{
    public static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    private PeriodicTimer? _timer;

    /// <summary>Timer, ExecuteAsync'in arka plan iş parçacığıyla yarışmaması için StartAsync içinde kurulur.</summary>
    public override Task StartAsync(CancellationToken cancellationToken)
    {
        _timer = new PeriodicTimer(Interval, timeProvider);
        return base.StartAsync(cancellationToken);
    }

    public override void Dispose()
    {
        _timer?.Dispose();
        base.Dispose();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timer = _timer ?? throw new InvalidOperationException("Servis StartAsync ile başlatılmalı.");

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var cleaner = scope.ServiceProvider.GetRequiredService<IReservationCleaner>();

                var removed = await cleaner.CleanAsync(stoppingToken);
                status.RecordRun(removed, timeProvider.GetUtcNow());
                logger.LogInformation("Süresi dolan {Count} ayırma silindi.", removed);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Kapanışta iptal beklenen durumdur.
        }
    }
}
