using System.Threading.Tasks;

namespace BaoEmcommerce.Data;

public interface IBaoEmcommerceDbSchemaMigrator
{
    Task MigrateAsync();
}
