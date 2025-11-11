using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace STOWorkplaceAutomation.Views
{
    public partial class PartEditWindow : Window
    {
        private Part _part;
        private bool _isEditMode;

        public PartEditWindow(Part part = null)
        {
            InitializeComponent();

            _part = part;
            _isEditMode = part != null;

            LoadCategories();

            if (_isEditMode)
            {
                LoadPartData();
                TitleTextBlock.Text = "✏️ Редактирование запчасти";
            }
            else
            {
                _part = new Part();
            }
        }

        private void LoadCategories()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                var categories = context.Parts
                    .Select(p => p.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                CategoryComboBox.ItemsSource = categories;
            }
        }

        private void LoadPartData()
        {
            NameTextBox.Text = _part.Name;
            ArticleNumberTextBox.Text = _part.ArticleNumber;
            ManufacturerTextBox.Text = _part.Manufacturer;
            CategoryComboBox.Text = _part.Category;
            DescriptionTextBox.Text = _part.Description;
            PriceTextBox.Text = _part.Price.ToString("F2");
            StockQuantityTextBox.Text = _part.Quantity.ToString(); // ← ЗАМЕНИТЕ если название другое
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название запчасти", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(CategoryComboBox.Text))
            {
                MessageBox.Show("Выберите или введите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                CategoryComboBox.Focus();
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                PriceTextBox.Focus();
                return;
            }

            if (!int.TryParse(StockQuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                StockQuantityTextBox.Focus();
                return;
            }

            // Сохранение
            _part.Name = NameTextBox.Text.Trim();
            _part.ArticleNumber = ArticleNumberTextBox.Text?.Trim();
            _part.Manufacturer = ManufacturerTextBox.Text?.Trim();
            _part.Category = CategoryComboBox.Text.Trim();
            _part.Description = DescriptionTextBox.Text?.Trim();
            _part.Price = price;
            _part.Quantity = quantity; // ← ЗАМЕНИТЕ если название другое

            try
            {
                using (var context = DbContextHelper.CreateDbContext())
                {
                    if (_isEditMode)
                    {
                        context.Parts.Update(_part);
                    }
                    else
                    {
                        context.Parts.Add(_part);
                    }

                    context.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"^[0-9.,]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private void IntegerTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"^[0-9]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }
    }
}
