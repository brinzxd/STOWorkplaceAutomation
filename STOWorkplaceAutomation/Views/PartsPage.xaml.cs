using Microsoft.EntityFrameworkCore;
using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace STOWorkplaceAutomation.Views
{
    public partial class PartsPage : Page
    {
        private List<Part> _allParts;

        public PartsPage()
        {
            InitializeComponent();
            LoadParts();
            LoadCategories();
        }

        private void LoadParts()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                _allParts = context.Parts.ToList();
                UpdateDataGrid(_allParts);
            }
        }

        private void LoadCategories()
        {
            var categories = new List<string> { "Все категории" };

            if (_allParts != null && _allParts.Any())
            {
                categories.AddRange(_allParts
                    .Select(p => p.Category)
                    .Distinct()
                    .OrderBy(c => c));
            }

            CategoryFilterComboBox.ItemsSource = categories;
            CategoryFilterComboBox.SelectedIndex = 0;
        }

        private void UpdateDataGrid(List<Part> parts)
        {
            PartsDataGrid.ItemsSource = parts;
            TotalCountTextBlock.Text = _allParts?.Count.ToString() ?? "0";
            DisplayedCountTextBlock.Text = parts?.Count.ToString() ?? "0";

            // Подсчёт общей стоимости на складе
            decimal totalValue = parts?.Sum(p => p.Price * p.Quantity) ?? 0;
            TotalValueTextBlock.Text = $"{totalValue:N2} руб.";
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allParts == null) return;

            var filtered = _allParts.AsEnumerable();

            // Фильтр по поиску
            string searchText = SearchTextBox.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    (p.ArticleNumber != null && p.ArticleNumber.ToLower().Contains(searchText)) ||
                    (p.Manufacturer != null && p.Manufacturer.ToLower().Contains(searchText)));
            }

            // Фильтр по категории
            string selectedCategory = CategoryFilterComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Все категории")
            {
                filtered = filtered.Where(p => p.Category == selectedCategory);
            }

            UpdateDataGrid(filtered.ToList());
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PartEditWindow();
            if (dialog.ShowDialog() == true)
            {
                MessageBox.Show("Запчасть успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadParts();
                LoadCategories();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int partId)
            {
                using (var context = DbContextHelper.CreateDbContext())
                {
                    var part = context.Parts.Find(partId);
                    if (part != null)
                    {
                        var dialog = new PartEditWindow(part);
                        if (dialog.ShowDialog() == true)
                        {
                            MessageBox.Show("Запчасть успешно обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadParts();
                            LoadCategories();
                        }
                    }
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int partId)
            {
                var result = MessageBox.Show(
                    "Вы действительно хотите удалить эту запчасть?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    using (var context = DbContextHelper.CreateDbContext())
                    {
                        var part = context.Parts.Find(partId);
                        if (part != null)
                        {
                            context.Parts.Remove(part);
                            context.SaveChanges();

                            MessageBox.Show("Запчасть успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadParts();
                            LoadCategories();
                        }
                    }
                }
            }
        }
    }
}
