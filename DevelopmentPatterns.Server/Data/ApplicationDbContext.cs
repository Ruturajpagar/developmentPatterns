using Microsoft.EntityFrameworkCore;
using DevelopmentPatterns.Server.Models;

namespace DevelopmentPatterns.Server.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext (DbContextOptions<ApplicationDbContext> options) : base (options) { }

        public DbSet<Name> Names { get; set; }
    }
}
