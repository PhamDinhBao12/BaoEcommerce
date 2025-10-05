using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BaoEmcommerce.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class BaoEmcommerceDbContextFactory : IDesignTimeDbContextFactory<BaoEmcommerceDbContext>
{
    public BaoEmcommerceDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        BaoEmcommerceEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<BaoEmcommerceDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new BaoEmcommerceDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../BaoEmcommerce.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
