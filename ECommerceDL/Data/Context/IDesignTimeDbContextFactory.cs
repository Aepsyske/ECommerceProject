using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ECommerceDL.Data.Context
{
    public class ECommerceDbContextFactory : IDesignTimeDbContextFactory<ECommerceDbContext>
    {
        public ECommerceDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ECommerceDbContext>();

            // Put your local SQL Server connection string here
            optionsBuilder.UseSqlServer("Server=.;Database=ShopProject;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

            return new ECommerceDbContext(optionsBuilder.Options);
        }
    }
}