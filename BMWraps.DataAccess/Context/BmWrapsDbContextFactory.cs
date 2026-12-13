using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BMWraps.DataAccess.Context;

public class BmWrapsDbContextFactory : IDesignTimeDbContextFactory<BmWrapsDbContext>
{
    public BmWrapsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BmWrapsDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=BMWrapsDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

        return new BmWrapsDbContext(optionsBuilder.Options);
    }
}
