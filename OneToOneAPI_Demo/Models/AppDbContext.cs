using Microsoft.EntityFrameworkCore;

namespace OneToOneAPI_Demo.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Passport> Passport { get; set; }
        public DbSet<Person> Person { get; set; }
    }
}
