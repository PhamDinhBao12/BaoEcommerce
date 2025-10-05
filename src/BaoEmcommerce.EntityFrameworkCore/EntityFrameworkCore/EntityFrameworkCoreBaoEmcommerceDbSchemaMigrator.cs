using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BaoEmcommerce.Data;
using Volo.Abp.DependencyInjection;

namespace BaoEmcommerce.EntityFrameworkCore;

public class EntityFrameworkCoreBaoEmcommerceDbSchemaMigrator
    : IBaoEmcommerceDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreBaoEmcommerceDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the BaoEmcommerceDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<BaoEmcommerceDbContext>()
            .Database
            .MigrateAsync();
    }
}
