using Microsoft.EntityFrameworkCore;
using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace STOWorkplaceAutomation.Views
{
    public partial class ServicesPage : Page
    {
        private List<Service> _allServices;

        public ServicesPage()
        {
            InitializeComponent();
            LoadServices();
            LoadCategories();
        }

        private void LoadServices()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                _allServices = context.Services.ToList();
                UpdateDataGrid(_allServices);
            }
        }

        private void LoadCategories()
        {
            var categories = new List<string> { "Все категории" };

            if (_allServices != null && _allServices.Any())
            {
                categories.AddRange(_allServices
                    .Select(s => s.Category)
                    .Distinct()
                    .OrderBy(c => c));
            }

            CategoryFilterComboBox.ItemsSource = categories;
            CategoryFilterComboBox.SelectedIndex = 0;
        }

        private void UpdateDataGrid(List<Service> services)
        {
            ServicesDataGrid.ItemsSource = services;
            TotalCountTextBlock.Text = _allServices?.Count.ToString() ?? "0";
            DisplayedCountTextBlock.Text = services?.Count.ToString() ?? "0";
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
            if (_allServices == null) return;

            var filtered = _allServices.AsEnumerable();

            // Фильтр по поиску
            string searchText = SearchTextBox.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(s =>
                    s.Name.ToLower().Contains(searchText) ||
                    (s.Description != null && s.Description.ToLower().Contains(searchText)));
            }

            // Фильтр по категории
            string selectedCategory = CategoryFilterComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Все категории")
            {
                filtered = filtered.Where(s => s.Category == selectedCategory);
            }

            UpdateDataGrid(filtered.ToList());
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления услуги будет реализована в следующем шаге",
                          "Информация",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int serviceId)
            {
                MessageBox.Show($"Редактирование услуги ID: {serviceId}\n(будет реализовано в следующем шаге)",
                              "Информация",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int serviceId)
            {
                var result = MessageBox.Show(
                    "Вы действительно хотите удалить эту услугу?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    using (var context = DbContextHelper.CreateDbContext())
                    {
                        var service = context.Services.Find(serviceId);
                        if (service != null)
                        {
                            context.Services.Remove(service);
                            context.SaveChanges();

                            MessageBox.Show("Услуга успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadServices();
                        }
                    }
                }
            }
        }
    }
}
