using Volo.Abp.Modularity;

namespace BaoEmcommerce;

[DependsOn(
    typeof(BaoEmcommerceDomainModule),
    typeof(BaoEmcommerceTestBaseModule)
)]
public class BaoEmcommerceDomainTestModule : AbpModule
{

}
