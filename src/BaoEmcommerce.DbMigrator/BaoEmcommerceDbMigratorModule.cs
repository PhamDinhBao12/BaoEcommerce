using BaoEmcommerce.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace BaoEmcommerce.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(BaoEmcommerceEntityFrameworkCoreModule),
    typeof(BaoEmcommerceApplicationContractsModule)
)]
public class BaoEmcommerceDbMigratorModule : AbpModule
{
}
