using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace STOWorkplaceAutomation.Views
{
    public partial class ServiceEditWindow : Window
    {
        private Service _service;
        private bool _isEditMode;

        public ServiceEditWindow(Service service = null)
        {
            InitializeComponent();

            _service = service;
            _isEditMode = service != null;

            LoadCategories();

            if (_isEditMode)
            {
                LoadServiceData();
                TitleTextBlock.Text = "✏️ Редактирование услуги";
            }
            else
            {
                _service = new Service();
            }
        }

        private void LoadCategories()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                var categories = context.Services
                    .Select(s => s.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                CategoryComboBox.ItemsSource = categories;
            }
        }

        private void LoadServiceData()
        {
            NameTextBox.Text = _service.Name;
            CategoryComboBox.Text = _service.Category;
            DescriptionTextBox.Text = _service.Description;
            PriceTextBox.Text = _service.Price.ToString("F2");
            DurationTextBox.Text = _service.DurationHours.ToString("F1");
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название услуги", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(CategoryComboBox.Text))
            {
                MessageBox.Show("Выберите или введите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                CategoryComboBox.Focus();
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                PriceTextBox.Focus();
                return;
            }

            if (!decimal.TryParse(DurationTextBox.Text, out decimal duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                DurationTextBox.Focus();
                return;
            }

            // Сохранение
            _service.Name = NameTextBox.Text.Trim();
            _service.Category = CategoryComboBox.Text.Trim();
            _service.Description = DescriptionTextBox.Text?.Trim();
            _service.Price = price;
            _service.DurationHours = duration;

            try
            {
                using (var context = DbContextHelper.CreateDbContext())
                {
                    if (_isEditMode)
                    {
                        context.Services.Update(_service);
                    }
                    else
                    {
                        context.Services.Add(_service);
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
            // Разрешаем только цифры, точку и запятую
            Regex regex = new Regex(@"^[0-9.,]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }
    }
}
