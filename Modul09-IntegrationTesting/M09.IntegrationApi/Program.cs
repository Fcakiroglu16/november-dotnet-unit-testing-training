using M09.IntegrationApi.Background;
using M09.IntegrationApi.Data;
using M09.IntegrationApi.Endpoints;
using M09.IntegrationApi.External;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=books.db"));

builder.Services.AddHttpClient<ICurrencyClient, HttpCurrencyClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Currency:BaseAddress"] ?? "https://kur.ornek/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IReservationCleaner, ExpiredReservationCleaner>();
builder.Services.AddSingleton<ReservationCleanupStatus>();
builder.Services.AddHostedService<ReservationCleanupService>();

builder.Services.AddAuthentication();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapBookEndpoints();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/health/reservation-cleanup", (ReservationCleanupStatus status) =>
    TypedResults.Ok(new ReservationCleanupStatusResponse(
        status.CompletedRuns, status.LastRemovedCount, status.LastRunAtUtc)));

app.Run();

// Top-level Program sınıfını test projesine public açar.
public partial class Program;
