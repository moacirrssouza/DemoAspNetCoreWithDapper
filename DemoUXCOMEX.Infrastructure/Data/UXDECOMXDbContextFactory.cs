using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DemoUXCOMEX.Infrastructure.Data;

public class UXDECOMXDbContextFactory : IDesignTimeDbContextFactory<UXDECOMXDbContext>
{
    public UXDECOMXDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<UXDECOMXDbContext>();
        optionsBuilder.UseSqlServer("Server=localhost;Database=DemoDB;User Id=sa;Password=sa#123456;Encrypt=True;TrustServerCertificate=True;");

        return new UXDECOMXDbContext(optionsBuilder.Options);
    }
}