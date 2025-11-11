using Microsoft.EntityFrameworkCore;
using STOWorkplaceAutomation.Helpers;
using STOWorkplaceAutomation.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace STOWorkplaceAutomation.Views
{
    public partial class ClientsPage : Page
    {
        private List<Client> _allClients;

        public ClientsPage()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            using (var context = DbContextHelper.CreateDbContext())
            {
                _allClients = context.Clients.ToList();
                UpdateDataGrid(_allClients);
            }
        }

        private void UpdateDataGrid(List<Client> clients)
        {
            ClientsDataGrid.ItemsSource = clients;
            TotalCountTextBlock.Text = _allClients?.Count.ToString() ?? "0";
            DisplayedCountTextBlock.Text = clients?.Count.ToString() ?? "0";
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_allClients == null) return;

            string searchText = SearchTextBox.Text?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(searchText))
            {
                UpdateDataGrid(_allClients);
                return;
            }

            var filtered = _allClients.Where(c =>
                c.FullName.ToLower().Contains(searchText) ||
                (c.Phone != null && c.Phone.Contains(searchText)) ||
                (c.Email != null && c.Email.ToLower().Contains(searchText)) ||
                (c.CarBrand != null && c.CarBrand.ToLower().Contains(searchText)) ||
                (c.CarModel != null && c.CarModel.ToLower().Contains(searchText)) ||
                (c.CarNumber != null && c.CarNumber.ToLower().Contains(searchText))
            ).ToList();

            UpdateDataGrid(filtered);
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ClientEditWindow();
            if (dialog.ShowDialog() == true)
            {
                MessageBox.Show("Клиент успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadClients();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int clientId)
            {
                using (var context = DbContextHelper.CreateDbContext())
                {
                    var client = context.Clients.Find(clientId);
                    if (client != null)
                    {
                        var dialog = new ClientEditWindow(client);
                        if (dialog.ShowDialog() == true)
                        {
                            MessageBox.Show("Клиент успешно обновлён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadClients();
                        }
                    }
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int clientId)
            {
                var result = MessageBox.Show(
                    "Вы действительно хотите удалить этого клиента?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    using (var context = DbContextHelper.CreateDbContext())
                    {
                        var client = context.Clients.Find(clientId);
                        if (client != null)
                        {
                            context.Clients.Remove(client);
                            context.SaveChanges();

                            MessageBox.Show("Клиент успешно удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadClients();
                        }
                    }
                }
            }
        }
    }
}
