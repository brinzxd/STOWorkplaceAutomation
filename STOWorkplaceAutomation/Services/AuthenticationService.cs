using STOWorkplaceAutomation.Data;
using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace STOWorkplaceAutomation.Services
{
    /// <summary>
    /// Сервис для аутентификации пользователей
    /// </summary>
    public class AuthenticationService
    {
        public User CurrentUser { get; private set; }

        /// <summary>
        /// Вход в систему
        /// </summary>
        public bool Login(string username, string password)
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                string passwordHash = HashPassword(password);

                var user = context.Users
                    .FirstOrDefault(u => u.Username == username && u.PasswordHash == passwordHash && u.IsActive);

                if (user != null)
                {
                    CurrentUser = user;
                    return true;
                }

                return false;
            }
        }

        /// <summary>
        /// Выход из системы
        /// </summary>
        public void Logout()
        {
            CurrentUser = null;
        }

        /// <summary>
        /// Проверка, авторизован ли пользователь
        /// </summary>
        public bool IsAuthenticated => CurrentUser != null;

        /// <summary>
        /// Хеширование пароля
        /// </summary>
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
