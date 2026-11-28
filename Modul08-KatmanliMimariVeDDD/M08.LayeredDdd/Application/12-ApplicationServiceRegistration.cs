using M08.LayeredDdd.Application.Cqrs;
using M08.LayeredDdd.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace M08.LayeredDdd.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();

        services.AddScoped<ICommandHandler<PlaceOrderCommand, PlaceOrderResult>, PlaceOrderHandler>();

        services.AddSingleton<ICommandValidator<PlaceOrderCommand>, PlaceOrderCommandValidator>();

        // Açık generic kayıt; kayıt sırası = çalışma sırası (ilk kaydedilen en dışta).
        services.AddScoped(typeof(ICommandPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
