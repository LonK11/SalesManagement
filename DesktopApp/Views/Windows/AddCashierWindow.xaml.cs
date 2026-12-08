
using DesktopApp.Services;
using DesktopApp.ViewModels.Windows;
using Shared.DTOs.Cashiers;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    public partial class AddCashierWindow : Window
    {
        private readonly AddCashierViewModel _viewModel;

        public CreateCashierDto? CreatedCashier { get; private set; }

        public AddCashierWindow(RoleApiService roleApiService)
        {
            InitializeComponent();

            _viewModel = new AddCashierViewModel(roleApiService);
            DataContext = _viewModel;

            Loaded += AddCashierWindow_Loaded;
        }

        private async void AddCashierWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            try
            {
                LoadingText.Visibility = Visibility.Visible;
                await _viewModel.LoadRolesAsync();
            }
            catch
            {
                MessageBox.Show(
                    "Не удалось загрузить список ролей. Проверьте подключение к серверу.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Close();
            }
            finally
            {
                LoadingText.Visibility = Visibility.Collapsed;
            }
        }

        private void PasswordBox_PasswordChanged(
            object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PasswordBox.Password;
        }

        private void AddButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_viewModel.Lastname) ||
                string.IsNullOrWhiteSpace(_viewModel.Firstname) ||
                string.IsNullOrWhiteSpace(_viewModel.Login) ||
                string.IsNullOrWhiteSpace(_viewModel.Password))
            {
                ShowValidationError("Заполните фамилию, имя, логин и пароль.");
                return;
            }

            if (_viewModel.Lastname.Length > 50 ||
                _viewModel.Firstname.Length > 50 ||
                _viewModel.Surname.Length > 50 ||
                _viewModel.Login.Length > 50)
            {
                ShowValidationError("ФИО и логин не должны превышать 50 символов.");
                return;
            }

            if (_viewModel.Password.Length < 8)
            {
                ShowValidationError("Пароль должен содержать не менее 8 символов.");
                return;
            }

            if (_viewModel.IdRole <= 0)
            {
                ShowValidationError("Выберите роль кассира.");
                return;
            }

            CreatedCashier = new CreateCashierDto
            {
                Lastname = _viewModel.Lastname.Trim(),
                Firstname = _viewModel.Firstname.Trim(),
                Surname = string.IsNullOrWhiteSpace(_viewModel.Surname)
                    ? null
                    : _viewModel.Surname.Trim(),
                Login = _viewModel.Login.Trim(),
                Password = _viewModel.Password,
                IdRole = _viewModel.IdRole
            };

            DialogResult = true;
        }

        private void CancelButton_Click(
            object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void ShowValidationError(string message)
        {
            MessageBox.Show(
                message,
                "Проверка данных",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}
