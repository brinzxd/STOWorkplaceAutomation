using Microsoft.EntityFrameworkCore;
using STOWorkplaceAutomation.Models;

namespace STOWorkplaceAutomation.Data
{
    /// <summary>
    /// Контекст базы данных приложения
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet для каждой таблицы
        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderService> OrderServices { get; set; }
        public DbSet<OrderPart> OrderParts { get; set; }
        public DbSet<Request> Requests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка связей many-to-many через промежуточные таблицы
            modelBuilder.Entity<OrderService>()
                .HasOne(os => os.Order)
                .WithMany(o => o.OrderServices)
                .HasForeignKey(os => os.OrderId);

            modelBuilder.Entity<OrderService>()
                .HasOne(os => os.Service)
                .WithMany(s => s.OrderServices)
                .HasForeignKey(os => os.ServiceId);

            modelBuilder.Entity<OrderPart>()
                .HasOne(op => op.Order)
                .WithMany(o => o.OrderParts)
                .HasForeignKey(op => op.OrderId);

            modelBuilder.Entity<OrderPart>()
                .HasOne(op => op.Part)
                .WithMany(p => p.OrderParts)
                .HasForeignKey(op => op.PartId);

            // Настройка уникальных индексов
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // Начальные данные (seed data)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Создание администратора по умолчанию
            modelBuilder.Entity<User>().HasData(
    new User
    {
        UserId = 1,
        Username = "admin",
        PasswordHash = HashPassword("admin123"),
        Role = "Admin",
        FullName = "Администратор",
        Email = "admin@sto.by",
        Phone = "+375291234567",  // ← ДОБАВЬТЕ ЭТУ СТРОКУ
        IsActive = true,
        CreatedAt = DateTime.Now
    }
);


            // Примеры услуг
            modelBuilder.Entity<Service>().HasData(
                new Service { ServiceId = 1, Name = "Замена масла", Description = "Замена моторного масла и масляного фильтра", Price = 50.00m, Category = "ТО", DurationHours = 0.5M, IsAvailable = true },
                new Service { ServiceId = 2, Name = "Диагностика двигателя", Description = "Компьютерная диагностика двигателя", Price = 30.00m, Category = "Диагностика", DurationHours = 0.75M, IsAvailable = true },
                new Service { ServiceId = 3, Name = "Развал-схождение", Description = "Регулировка углов установки колес", Price = 40.00m, Category = "Регулировка", DurationHours = 1, IsAvailable = true }
            );

            // Примеры запчастей
            modelBuilder.Entity<Part>().HasData(
                new Part { PartId = 1, Name = "Масляный фильтр", ArticleNumber = "OF-001", Description = "Оригинальный масляный фильтр", Price = 15.00m, Category = "Фильтры", Manufacturer = "Mann", Quantity = 50, IsAvailable = true },
                new Part { PartId = 2, Name = "Воздушный фильтр", ArticleNumber = "AF-002", Description = "Воздушный фильтр двигателя", Price = 12.00m, Category = "Фильтры", Manufacturer = "Bosch", Quantity = 30, IsAvailable = true },
                new Part { PartId = 3, Name = "Тормозные колодки", ArticleNumber = "BP-003", Description = "Передние тормозные колодки", Price = 60.00m, Category = "Тормоза", Manufacturer = "Brembo", Quantity = 20, IsAvailable = true }
            );
        }

        // Простая функция хеширования (в реальном проекте используйте BCrypt)
        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
