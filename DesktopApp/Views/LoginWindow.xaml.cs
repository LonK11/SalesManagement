using DesktopApp.Models;
using DesktopApp.Services;
using DesktopApp.ViewModels;
using System.Windows;

namespace DesktopApp.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly UserSession _userSession;
        public LoginWindow(
            AuthApiService authApiService,
            UserSession userSession)
        {
            InitializeComponent();

            _userSession = userSession;

            var viewModel = new LoginViewModel(authApiService, userSession);

            viewModel.LoginSucceeded += OnLoginSucceeded;

            DataContext = viewModel;
        }
        private void PasswordBox_PasswordChanged(
           object sender,
            RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel viewModel)
            {
                viewModel.Password = PasswordBox.Password;
            }
        }
        private void OnLoginSucceeded()
        {
            var app = (App)Application.Current;

            var mainWindow = new MainWindow(
                _userSession,
                app.ProductApiService,
                app.ClientApiService,
                app.CashierApiService,
                app.RoleApiService,
                app.OrderApiService);

            Application.Current.MainWindow = mainWindow;

            mainWindow.Show();

            Close();
        }
    }
}
