using M09.IntegrationApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace M09.IntegrationApi.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    public DbSet<BookReservation> Reservations => Set<BookReservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.Isbn).IsUnique();

            entity.Property(x => x.Isbn).IsRequired().HasMaxLength(20);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Author).IsRequired().HasMaxLength(100);

            // SQLite decimal desteklemez; fiyat kuruş olarak INTEGER saklanır (double kullanmayın, yuvarlama hatası).
            entity.Property(x => x.PriceTry).HasConversion(
                tl => (long)decimal.Round(tl * 100m, MidpointRounding.AwayFromZero),
                kurus => kurus / 100m);
        });

        modelBuilder.Entity<BookReservation>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CustomerEmail).IsRequired().HasMaxLength(200);

            // SQLite DateTimeOffset karşılaştırmasını çeviremez; UTC tick olarak saklanır.
            entity.Property(x => x.ExpiresAtUtc)
                .HasConversion(v => v.UtcTicks, v => new DateTimeOffset(v, TimeSpan.Zero));
        });
    }
}
