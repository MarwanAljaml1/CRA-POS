using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Muslim.Application.Users;
using Muslim.Assembly.Helper;
using Muslim.EntityAndDto.Dtos;
using Muslim.EntityAndDto.Entitys;
using Muslim.Helpers;
using Muslim.Inject;
using Muslim.Validator;
using PointOfSale.Integration.Services;



namespace CraBackgroundService.InjectionService;

public static class DependencyInjectionService
{
    //todo:create AutoAddSingleton
    //todo:insure this class run one time
    public static IServiceCollection AutoInjectedServices(this IServiceCollection services)
    {
        List<InjectionAttribute> sortedAttributes = new();

        IEnumerable<Type> types = AssemblyHelper.GetTypes()
            .Where(
                     t => t.IsPublic
                     && t.IsClass && !t.IsSubclassOf(typeof(Dto))
                     && !t.IsSubclassOf(typeof(Entity))
            );
        foreach (Type type in types)
        {
            object[] attributes = type.GetCustomAttributes(typeof(InjectionAttribute), false);
            if (attributes.Length != 0)
                sortedAttributes.AddRange(attributes.Cast<InjectionAttribute>());

        }

        sortedAttributes = sortedAttributes.OrderBy(x => x.Order).Distinct().ToList();

        foreach (InjectionAttribute attribute in sortedAttributes)
        {
            services.AddScoped(attribute.Interface, attribute.Implementation);
        }

        services.AddScoped<ICurrentUser, CurrentUserHelper>();
        services.AddSingleton<IPointOfSaleService, PointOfSaleService>();

        return services;
    }

    public static IServiceCollection AddAutoScoped(this IServiceCollection services)
    {


        // Get all types from the Services class that are interfaces and implement IAutoInjection
        IEnumerable<Type> interfaceTypes = AssemblyHelper.GetTypes()
            .Where(a => a.IsInterface && a.GetInterfaces().Any(i => i == typeof(IAutoInjection)));

        // Get all types from the Services class that are classes and implement IAutoInjection
        List<Type> implementationTypes = AssemblyHelper.GetTypes()
            .Where(a => a.IsClass && a.GetInterfaces().Any(i => i == typeof(IAutoInjection))).ToList();

        // Get all types from the Services class that inherit from the Profile class
        IEnumerable<Type> autoMapperTypes = AssemblyHelper.GetTypes()
            .Where(a => a.BaseType == typeof(Profile));

        // For each interface type that implements IAutoInjection
        foreach (Type interfaceType in interfaceTypes)
        {
            // Get the implementation types that implement the interface
            IEnumerable<Type> types = implementationTypes
                .Where(a => a.GetInterfaces()
                    .Any(
                            i => i.Name == interfaceType.Name
                             && a.Namespace == interfaceType.Namespace
                        )
                );

            // Add the implementation type to the service collection as a scoped service
            foreach (Type type in types)
            {
                services.AddScoped(interfaceType, type);
            }
        }

        // For each type that inherits from the Profile class
        foreach (var type in autoMapperTypes) services.AddAutoMapper(type);

        // Return the service collection
        return services;
    }


    public static IServiceCollection ConfigureValidator(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(AssemblyHelper.GetAssembly("Muslim.Application"));

        // Set the service provider
        ValidateResult.SetServiceProvider(services.BuildServiceProvider());

        return services;
        // Other configuration code...
    }

    public static IServiceCollection AddEfDbContext<TYpeContext>(this IServiceCollection services)
    where TYpeContext : DbContext
    {

        services.AddDbContext<TYpeContext>(
            options => options.UseSqlServer(
                sqlServerOptionsAction: b => b.MigrationsAssembly(typeof(TYpeContext).Assembly.FullName))
        );


        return services;

    }

    public static IServiceCollection ConfigureInjectExtensions(this IServiceCollection services)
    {
        InjectExtensions.SetServiceProvider(services.BuildServiceProvider());

        return services;
    }

}

