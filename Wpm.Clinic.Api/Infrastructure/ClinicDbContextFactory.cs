using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Wpm.Clinic.Api.Infrastructure
{
    public class ClinicDbContextFactory : IDesignTimeDbContextFactory<ClinicDbContext>
    {
        public ClinicDbContext CreateDbContext(string[] args)
        {
            DbContextOptionsBuilder<ClinicDbContext> optionsBuilder = new();
            optionsBuilder.UseSqlite("Data source=WpmClinic.db");

            return new ClinicDbContext(optionsBuilder.Options);
        }
    }
}
