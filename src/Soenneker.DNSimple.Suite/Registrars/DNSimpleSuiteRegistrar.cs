using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.DNSimple.Contacts;
using Soenneker.DNSimple.Contacts.Abstract;
using Soenneker.DNSimple.Domains;
using Soenneker.DNSimple.Domains.Abstract;
using Soenneker.DNSimple.Identity;
using Soenneker.DNSimple.Identity.Abstract;
using Soenneker.DNSimple.Registrar;
using Soenneker.DNSimple.Registrar.Abstract;
using Soenneker.DNSimple.OpenApiClientUtil.Registrars;

namespace Soenneker.DNSimple.Suite.Registrars;

/// <summary>
/// A comprehensive suite of utility libraries for DNSimple's API
/// </summary>
public static class DNSimpleSuiteRegistrar
{
    /// <summary>
    /// Adds the DNSimple suite as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddDNSimpleSuiteAsSingleton(this IServiceCollection services)
    {
        services.AddDNSimpleOpenApiClientUtilAsSingleton();
        services.TryAddSingleton<IDNSimpleRegistrarUtil, DNSimpleRegistrarUtil>();
        services.TryAddSingleton<IDNSimpleDelegationUtil, DNSimpleDelegationUtil>();
        services.TryAddSingleton<IDNSimpleDomainsUtil, DNSimpleDomainsUtil>();
        services.TryAddSingleton<IDNSimpleIdentityUtil, DNSimpleIdentityUtil>();
        services.TryAddSingleton<IDNSimpleContactsUtil, DNSimpleContactsUtil>();

        return services;
    }

    /// <summary>
    /// Adds  the DNSimple suite as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddDNSimpleSuiteAsScoped(this IServiceCollection services)
    {
        services.AddDNSimpleOpenApiClientUtilAsSingleton();
        services.TryAddScoped<IDNSimpleRegistrarUtil, DNSimpleRegistrarUtil>();
        services.TryAddScoped<IDNSimpleDelegationUtil, DNSimpleDelegationUtil>();
        services.TryAddScoped<IDNSimpleDomainsUtil, DNSimpleDomainsUtil>();
        services.TryAddScoped<IDNSimpleIdentityUtil, DNSimpleIdentityUtil>();
        services.TryAddScoped<IDNSimpleContactsUtil, DNSimpleContactsUtil>();

        return services;
    }
}