using STOWorkplaceAutomation.Data;
using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System.Collections.Generic;
using System.Linq;

namespace STOWorkplaceAutomation.Services
{
    /// <summary>
    /// Сервис для работы с каталогом услуг
    /// </summary>
    public class ServiceCatalogService
    {
        /// <summary>
        /// Получить все услуги
        /// </summary>
        public List<Service> GetAllServices()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                return context.Services.Where(s => s.IsAvailable).ToList();
            }
        }

        /// <summary>
        /// Поиск услуг по названию
        /// </summary>
        public List<Service> SearchServices(string searchText)
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                return context.Services
                    .Where(s => s.IsAvailable &&
                           (s.Name.Contains(searchText) || s.Description.Contains(searchText)))
                    .ToList();
            }
        }

        /// <summary>
        /// Фильтрация услуг по категории
        /// </summary>
        public List<Service> GetServicesByCategory(string category)
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                return context.Services
                    .Where(s => s.IsAvailable && s.Category == category)
                    .ToList();
            }
        }

        /// <summary>
        /// Получить все категории услуг
        /// </summary>
        public List<string> GetCategories()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                return context.Services
                    .Where(s => s.IsAvailable)
                    .Select(s => s.Category)
                    .Distinct()
                    .ToList();
            }
        }
    }
}
