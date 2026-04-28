using System;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using D365Apis.Auth;
using D365Apis.Configuration;
using D365Apis.Invoices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace D365Apis.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddD365Apis(this IServiceCollection services, IConfiguration configuration)
    {
        if (services == null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        if (configuration == null)
        {
            throw new ArgumentNullException(nameof(configuration));
        }

        services.TryAddSingleton<ID365InfoAccessor>(_ => new ConfigurationD365InfoAccessor(configuration));

        services.AddHttpClient(AuthService.AuthClientName);
        services.AddSingleton<AuthService>();
        services.AddSingleton<ID365AuthValidator, D365AuthValidator>();

        services.AddSingleton<Func<CancellationToken, Task<string>>>(sp =>
        {
            var auth = sp.GetRequiredService<AuthService>();
            return ct => auth.GetAccessTokenAsync(ct);
        });

        services.AddHttpClient<InvoicesApiService>(client =>
        {
            if (!client.DefaultRequestHeaders.Accept.Any())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }
        });

        services.AddTransient<IInvoicesApiService, InvoicesApiService>();
        services.AddTransient<IUsersApiService, UsersApiService>();

        return services;
    }
}
