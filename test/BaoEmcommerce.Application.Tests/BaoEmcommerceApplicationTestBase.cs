using Volo.Abp.Modularity;

namespace BaoEmcommerce;

public abstract class BaoEmcommerceApplicationTestBase<TStartupModule> : BaoEmcommerceTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
