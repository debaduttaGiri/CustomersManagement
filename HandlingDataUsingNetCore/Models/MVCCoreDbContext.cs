using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace HandlingDataUsingNetCore.Models
{
    public class MVCCoreDbContext:DbContext
    {
        public MVCCoreDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }

    }
}
