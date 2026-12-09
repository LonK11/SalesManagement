using DesktopApp.Models;
using DesktopApp.Services;
using DesktopApp.Views;
using DesktopApp.Views.Pages;
using DesktopApp.Views.Windows;
using System.Windows;
using System.Windows.Controls;

namespace DesktopApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly UserSession _userSession;
        private readonly ProductApiService _productApiService;
        private readonly ClientApiService _clientApiService;
        private readonly CashierApiService _cashierApiService;
        private readonly RoleApiService _roleApiService;
        private readonly OrderApiService _orderApiService;
        public MainWindow(
            UserSession userSession,
            ProductApiService productApiService,
            ClientApiService clientApiService,
            CashierApiService cashierApiService,
            RoleApiService roleApiService,
            OrderApiService orderApiService)
        {
            InitializeComponent();

            _userSession = userSession;
            _productApiService = productApiService;
            _clientApiService = clientApiService;
            _cashierApiService = cashierApiService;
            _roleApiService = roleApiService;
            _orderApiService = orderApiService;

            DataContext = _userSession;

           

            MainFrame.Navigate(new HomePage());
        }
        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new HomePage());
        }

        private void ProductButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new ProductsPage(
                _productApiService,
                _userSession));
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new ClientsPage(_clientApiService));
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new OrdersPage(
                _orderApiService,
                _clientApiService,
                _productApiService,
                _cashierApiService,
                _userSession));
        }
        private void CashiersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new CashiersPage(
                 _cashierApiService,
                 _roleApiService));
        }
        private void RolesButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new RolesPage(_roleApiService));
        }
        private void NavigateToPage(Page page)
        {
            MainFrame.Navigate(page);
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы действительно хотите выйти из аккаунта?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            _userSession.Clear();

            var app = (App)Application.Current;

            var loginWindow = new LoginWindow(
                app.AuthApiService,
                _userSession);

            Application.Current.MainWindow = loginWindow;

            loginWindow.Show();
            Close();
        }

    }
}