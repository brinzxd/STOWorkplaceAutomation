using System.Windows;
using System.Windows.Controls;

namespace STOWorkplaceAutomation.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string tag)
            {
                switch (tag)
                {
                    case "Services":
                        ShowServicesPage();
                        break;
                    case "Parts":
                        ShowPartsPage();
                        break;
                    case "Orders":
                        ShowOrdersPage();
                        break;
                    case "Clients":
                        ShowClientsPage();
                        break;
                    case "Requests":
                        ShowRequestsPage();
                        break;
                    case "Stock":
                        ShowStockPage();
                        break;
                    case "Reports":
                        ShowReportsPage();
                        break;
                    case "Settings":
                        ShowSettingsPage();
                        break;
                }
            }
        }

        private void ShowServicesPage()
        {
            ContentFrame.Navigate(new ServicesPage());
        }

        private void ShowPartsPage()
        {
            ContentFrame.Navigate(new PartsPage());
        }


        private void ShowOrdersPage()
        {
            ContentFrame.Content = new TextBlock
            {
                Text = "Здесь будет страница Заказ-наряды",
                FontSize = 24,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private void ShowClientsPage()
        {
            ContentFrame.Navigate(new ClientsPage());
        }

        private void ShowRequestsPage()
        {
            ContentFrame.Content = new TextBlock
            {
                Text = "Здесь будет страница Заявки",
                FontSize = 24,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private void ShowStockPage()
        {
            ContentFrame.Content = new TextBlock
            {
                Text = "Здесь будет страница Склад",
                FontSize = 24,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private void ShowReportsPage()
        {
            ContentFrame.Content = new TextBlock
            {
                Text = "Здесь будет страница Отчёты",
                FontSize = 24,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private void ShowSettingsPage()
        {
            ContentFrame.Content = new TextBlock
            {
                Text = "Здесь будет страница Настройки",
                FontSize = 24,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы действительно хотите выйти из системы?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}
