using STOWorkplaceAutomation.Commands;
using STOWorkplaceAutomation.Models;
using STOWorkplaceAutomation.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace STOWorkplaceAutomation.ViewModels
{
    /// <summary>
    /// ViewModel для страницы каталога услуг
    /// </summary>
    public class ServicesViewModel : INotifyPropertyChanged
    {
        private readonly ServiceCatalogService _serviceService;
        private ObservableCollection<Service> _services;
        private ObservableCollection<string> _categories;
        private string _searchText;
        private string _selectedCategory;
        private Service _selectedService;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<Service> Services
        {
            get => _services;
            set
            {
                _services = value;
                OnPropertyChanged(nameof(Services));
            }
        }

        public ObservableCollection<string> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
            }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));
                FilterServices();
            }
        }

        public Service SelectedService
        {
            get => _selectedService;
            set
            {
                _selectedService = value;
                OnPropertyChanged(nameof(SelectedService));
            }
        }

        public RelayCommand SearchCommand { get; }
        public RelayCommand ClearSearchCommand { get; }
        public RelayCommand RefreshCommand { get; }

        public ServicesViewModel()
        {
            _serviceService = new ServiceCatalogService();

            SearchCommand = new RelayCommand(Search);
            ClearSearchCommand = new RelayCommand(ClearSearch);
            RefreshCommand = new RelayCommand(Refresh);

            LoadData();
        }

        private void LoadData()
        {
            var allServices = _serviceService.GetAllServices();
            Services = new ObservableCollection<Service>(allServices);

            var categories = _serviceService.GetCategories();
            categories.Insert(0, "Все категории");
            Categories = new ObservableCollection<string>(categories);
            SelectedCategory = "Все категории";
        }

        private void Search(object parameter)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                LoadData();
                return;
            }

            var results = _serviceService.SearchServices(SearchText);
            Services = new ObservableCollection<Service>(results);
        }

        private void ClearSearch(object parameter)
        {
            SearchText = string.Empty;
            SelectedCategory = "Все категории";
            LoadData();
        }

        private void FilterServices()
        {
            if (SelectedCategory == "Все категории")
            {
                LoadData();
            }
            else
            {
                var filtered = _serviceService.GetServicesByCategory(SelectedCategory);
                Services = new ObservableCollection<Service>(filtered);
            }
        }

        private void Refresh(object parameter)
        {
            LoadData();
            MessageBox.Show("Данные обновлены", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
