using DesktopApp.Models;
using DesktopApp.Services;
using System.Net.Http;
using System.Windows;

namespace DesktopApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly UserSession _userSession;
        private readonly ProductApiService _productApiService;
        public MainWindow(
            UserSession userSession,
            ProductApiService productApiService)
        {
            InitializeComponent();

            _userSession = userSession;
            _productApiService = productApiService;

            DataContext = _userSession;
        }
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var products = await _productApiService.GetAllAsync();

                MessageBox.Show(
                    $"Успешно получено товаров: {products.Count}",
                    "Проверка API");
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Ошибка при запросе к API:\n{ex.Message}",
                    "Ошибка");
            }
        }
    }
}