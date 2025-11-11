using STOWorkplaceAutomation.Data;
using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System.Collections.Generic;
using System.Linq;

namespace STOWorkplaceAutomation.Services
{
    /// <summary>
    /// Сервис для работы с каталогом запчастей
    /// </summary>
    public class PartCatalogService
    {
        /// <summary>
        /// Получить все запчасти
        /// </summary>
        public List<Part> GetAllParts()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                return context.Parts.Where(p => p.IsAvailable && p.Quantity > 0).ToList();
            }
        }

        /// <summary>
        /// Поиск запчастей
        /// </summary>
        public List<Part> SearchParts(string searchText)
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                return context.Parts
                    .Where(p => p.IsAvailable && p.Quantity > 0 &&
                           (p.Name.Contains(searchText) ||
                            p.ArticleNumber.Contains(searchText) ||
                            p.Manufacturer.Contains(searchText)))
                    .ToList();
            }
        }

        /// <summary>
        /// Получить категории запчастей
        /// </summary>
        public List<string> GetCategories()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                return context.Parts
                    .Where(p => p.IsAvailable && p.Quantity > 0)
                    .Select(p => p.Category)
                    .Distinct()
                    .ToList();
            }
        }
    }
}
