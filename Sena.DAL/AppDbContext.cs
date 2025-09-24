using Microsoft.EntityFrameworkCore;
using Sena.DAL.Models;

namespace Sena.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Post> Posts { get; set; }
    }
}
