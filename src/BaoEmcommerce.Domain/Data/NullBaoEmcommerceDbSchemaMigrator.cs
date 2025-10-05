using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace BaoEmcommerce.Data;

/* This is used if database provider does't define
 * IBaoEmcommerceDbSchemaMigrator implementation.
 */
public class NullBaoEmcommerceDbSchemaMigrator : IBaoEmcommerceDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
