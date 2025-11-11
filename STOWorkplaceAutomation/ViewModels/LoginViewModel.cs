using STOWorkplaceAutomation.Commands;
using STOWorkplaceAutomation.Services;
using System.ComponentModel;
using System.Windows;

namespace STOWorkplaceAutomation.Views
{
    /// <summary>
    /// ViewModel для окна авторизации
    /// </summary>
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthenticationService _authService;
        private string _username;
        private string _errorMessage;

        public event PropertyChangedEventHandler PropertyChanged;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
                ErrorMessage = string.Empty; // Очищаем ошибку при вводе
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }

        public RelayCommand LoginCommand { get; }
        public RelayCommand ExitCommand { get; }

        public LoginViewModel()
        {
            _authService = new AuthenticationService();
            LoginCommand = new RelayCommand(Login, CanLogin);
            ExitCommand = new RelayCommand(Exit);
        }

        private bool CanLogin(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Username);
        }

        private void Login(object parameter)
        {
            // parameter содержит PasswordBox.Password
            var password = parameter as string;

            if (string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Введите пароль";
                return;
            }

            bool success = _authService.Login(Username, password);

            if (success)
            {
                // Открываем главное окно
                var mainWindow = new MainWindow();
                mainWindow.Show();

                // Закрываем окно авторизации
                Application.Current.Windows[0]?.Close();
            }
            else
            {
                ErrorMessage = "Неверный логин или пароль";
            }
        }

        private void Exit(object parameter)
        {
            Application.Current.Shutdown();
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
