using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace lab10api.Models
{
    public class Context: DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Invoice> Invoice { get; set; }

        public DbSet<Customer> Customer { get; set; }
    }
}
