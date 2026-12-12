using System.Threading.Tasks;
using Soenneker.Tests.Unit;

namespace Soenneker.TestHosts.Integration.Tests;

public sealed class IntegrationTestHostTests : UnitTest
{
    [Test]
    public async Task Concurrent_registrations_share_one_lazy_and_disposal_does_not_create_it()
    {
        var host = new IntegrationTestHost();
        var registrations = new object[100];
        Parallel.For(0, registrations.Length, i =>
        {
            host.RegisterFactory<IntegrationTestHostTests>("test");
            registrations[i] = host.GetFactory<IntegrationTestHostTests>();
        });
        var factory = host.GetFactory<IntegrationTestHostTests>();
        await host.DisposeAsync();
        await Assert.That(System.Array.TrueForAll(registrations, item => ReferenceEquals(item, factory))).IsTrue();
        await Assert.That(factory.IsValueCreated).IsFalse();
    }
}
