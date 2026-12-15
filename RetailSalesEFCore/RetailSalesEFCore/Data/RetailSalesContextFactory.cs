
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace RetailSalesEFCore.Data
{
    public class RetailSalesContextFactory
        : IDesignTimeDbContextFactory<RetailSalesContext>
    {
        public RetailSalesContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString =
                configuration.GetConnectionString("RetailSalesConnection");

            var optionsBuilder =
                new DbContextOptionsBuilder<RetailSalesContext>();

            optionsBuilder.UseSqlServer(connectionString);

            return new RetailSalesContext(optionsBuilder.Options);
        }
    }
}
