using System.Reflection;
using FluentValidation;
using FullStack0507.MyApplication.Behaviours;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FullStack0507.MyApplication;

public static class ConfigureLayer
{
    public static IServiceCollection AddMyApplicaion(this IServiceCollection services)
    {
        Assembly applicationAssembly = Assembly.GetExecutingAssembly();

        //CQRS: MediatR scans this assembly (by reflection) and registers
        //every IRequestHandler / INotificationHandler found in the Usecases folders.
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(applicationAssembly);

            //FluentValidation runs before every handler and answers a Result failure (400).
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        //Every IValidator<T> of this assembly (AddProductCommandValidator, UpdateProductCommandValidator, ...).
        services.AddValidatorsFromAssembly(applicationAssembly, includeInternalTypes: true);

        return services;
    }
}
