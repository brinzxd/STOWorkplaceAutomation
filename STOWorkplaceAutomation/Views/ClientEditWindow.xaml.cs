using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System;
using System.Windows;

namespace STOWorkplaceAutomation.Views
{
    public partial class ClientEditWindow : Window
    {
        private Client _client;
        private bool _isEditMode;

        public ClientEditWindow(Client client = null)
        {
            InitializeComponent();

            _client = client;
            _isEditMode = client != null;

            if (_isEditMode)
            {
                LoadClientData();
                TitleTextBlock.Text = "✏️ Редактирование клиента";
            }
            else
            {
                _client = new Client();
            }
        }

        private void LoadClientData()
        {
            FullNameTextBox.Text = _client.FullName;
            PhoneTextBox.Text = _client.Phone;
            EmailTextBox.Text = _client.Email;
            AddressTextBox.Text = _client.Address;
            CarBrandTextBox.Text = _client.CarBrand;
            CarModelTextBox.Text = _client.CarModel;
            CarNumberTextBox.Text = _client.CarNumber;
            VINTextBox.Text = _client.VIN;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Введите ФИО клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Введите телефон клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneTextBox.Focus();
                return;
            }

            // Сохранение
            _client.FullName = FullNameTextBox.Text.Trim();
            _client.Phone = PhoneTextBox.Text.Trim();
            _client.Email = EmailTextBox.Text?.Trim();
            _client.Address = AddressTextBox.Text?.Trim();
            _client.CarBrand = CarBrandTextBox.Text?.Trim();
            _client.CarModel = CarModelTextBox.Text?.Trim();
            _client.CarNumber = CarNumberTextBox.Text?.Trim();
            _client.VIN = VINTextBox.Text?.Trim();

            try
            {
                using (var context = DbContextHelper.CreateDbContext())
                {
                    if (_isEditMode)
                    {
                        context.Clients.Update(_client);
                    }
                    else
                    {
                        context.Clients.Add(_client);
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
    }
}
