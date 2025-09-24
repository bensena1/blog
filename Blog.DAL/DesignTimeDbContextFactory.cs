// DesignTimeDbContextFactory.cs - Düzeltilmiş
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Blog.DAL
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Dinamik path bulma
            var basePath = Directory.GetCurrentDirectory();

            // Eğer Blog projesinin içindeyse, Blog klasörünü bul
            var blogPath = Path.Combine(basePath, "Blog");
            if (!Directory.Exists(blogPath))
            {
                // Bir üst dizine çık ve Blog klasörünü ara
                blogPath = Path.Combine(Directory.GetParent(basePath)?.FullName ?? basePath, "Blog");
            }

            if (!Directory.Exists(blogPath))
            {
                // Son çare: mevcut dizini kullan
                blogPath = basePath;
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(blogPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                // Varsayılan connection string
                connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=BlogDb;Trusted_Connection=True;";
            }

            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
