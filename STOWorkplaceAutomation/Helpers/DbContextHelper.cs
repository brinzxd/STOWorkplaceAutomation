using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using STOWorkplaceAutomation.Data;

namespace STOWorkplaceAutomation.Helpers
{
    /// <summary>
    /// Вспомогательный класс для создания DbContext
    /// </summary>
    public static class DbContextHelper
    {
        public static ApplicationDbContext CreateDbContext()
        {
            // Получение строки подключения из App.Configuration
            string connectionString = App.Configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Автоопределение версии сервера
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
