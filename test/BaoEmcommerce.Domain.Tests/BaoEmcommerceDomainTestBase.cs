using Volo.Abp.Modularity;

namespace BaoEmcommerce;

/* Inherit from this class for your domain layer tests. */
public abstract class BaoEmcommerceDomainTestBase<TStartupModule> : BaoEmcommerceTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
