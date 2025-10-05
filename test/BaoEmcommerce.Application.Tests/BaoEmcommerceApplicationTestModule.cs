using Volo.Abp.Modularity;

namespace BaoEmcommerce;

[DependsOn(
    typeof(BaoEmcommerceApplicationModule),
    typeof(BaoEmcommerceDomainTestModule)
)]
public class BaoEmcommerceApplicationTestModule : AbpModule
{

}
