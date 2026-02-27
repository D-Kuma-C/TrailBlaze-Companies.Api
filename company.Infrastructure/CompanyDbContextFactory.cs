using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace company.Infrastructure
{
    public class CompanyDbContextFactory : IDesignTimeDbContextFactory<CompanyDbContext>
    {
        public CompanyDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<CompanyDbContext>();
            optionsBuilder.UseNpgsql("Host=localhost;Port=1235;Database=company_db;Username=postgres;Password=1235")
                          .UseSnakeCaseNamingConvention();

            return new CompanyDbContext(optionsBuilder.Options);
        }
    }
}
