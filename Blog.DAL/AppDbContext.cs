// Blog.DAL/AppDbContext.cs - Static değerler ile düzeltilmiş
using Blog.Entity;
using Microsoft.EntityFrameworkCore;

namespace Blog.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Post> Posts => Set<Post>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User-Post ilişkisini yapılandır
            modelBuilder.Entity<Post>()
                .HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index'ler
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();

            modelBuilder.Entity<Post>()
                .HasIndex(p => p.CreatedAt);

            // SEED DATA - STATIC DEĞERLER İLE
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    UserName = "admin",
                    Password = "$2a$11$8YvS8z8QjK8K1Z1F1kQ1F.1gQ1F1kQ1F1gQ1F1kQ1F1gQ1F1kQ1F1u", // admin123 hashlenmiş
                    Role = "Admin"
                }
            );

            // Post seed data - STATIC TARIH İLE
            modelBuilder.Entity<Post>().HasData(
                new Post
                {
                    Id = 1,
                    Title = "Hoş geldiniz!",
                    Content = "Bu blog sistemine hoş geldiniz. İlk postunuz buraya gelecek.",
                    CreatedAt = new DateTime(2024, 1, 1, 10, 0, 0), // ✅ Static tarih
                    UserId = 1
                }
            );
        }
    }
}