using Microsoft.EntityFrameworkCore;

namespace ДЗ_15._По_вариантам.Model
{
    public class ApplicationDbContext : DbContext
    {
        // таблицы БД
        public required DbSet<Post> Posts { get; set; }
        public required DbSet<User> Users { get; set; }

        // конфигурирование подключения к БД
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = @"
                Data Source=DESKTOP-N9902F1;
                Initial Catalog=UsersPosts;
                Integrated Security=SSPI;
                Timeout=10;
                TrustServerCertificate=True;
            ";
            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
