using System;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.DNSimple.Contacts.Registrars;
using Soenneker.DNSimple.Delegation.Registrars;
using Soenneker.DNSimple.Domains.Registrars;
using Soenneker.DNSimple.Identity.Registrars;
using Soenneker.DNSimple.Registrar.Registrars;
using Soenneker.DNSimple.Suite.Registrars;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.DNSimple.Suite.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class DNSimpleSuiteTests : HostedUnitTest
{
    public DNSimpleSuiteTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }

    [Test]
    public void Suite_matches_individual_registrations_for_both_lifetimes()
    {
        foreach (bool scoped in new[] { true, false })
        {
            var expected = new ServiceCollection();
            var actual = new ServiceCollection();
            if (scoped)
            {
                expected.AddDNSimpleRegistrarUtilAsScoped().AddDNSimpleDelegationUtilAsScoped().AddDNSimpleDomainsUtilAsScoped()
                        .AddDNSimpleIdentityUtilAsScoped().AddDNSimpleContactsUtilAsScoped();
                actual.AddDNSimpleSuiteAsScoped().AddDNSimpleSuiteAsScoped();
            }
            else
            {
                expected.AddDNSimpleRegistrarUtilAsSingleton().AddDNSimpleDelegationUtilAsSingleton().AddDNSimpleDomainsUtilAsSingleton()
                        .AddDNSimpleIdentityUtilAsSingleton().AddDNSimpleContactsUtilAsSingleton();
                actual.AddDNSimpleSuiteAsSingleton().AddDNSimpleSuiteAsSingleton();
            }

            if (expected.Count != actual.Count)
                throw new InvalidOperationException("Suite registration count changed.");
            for (int i = 0; i < expected.Count; i++)
            {
                if (expected[i].ServiceType != actual[i].ServiceType || expected[i].ImplementationType != actual[i].ImplementationType ||
                    expected[i].Lifetime != actual[i].Lifetime)
                    throw new InvalidOperationException($"Unexpected registration for {expected[i].ServiceType}.");
            }
        }
    }
}
