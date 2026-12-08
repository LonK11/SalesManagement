
using DesktopApp.ViewModels.Windows;
using Shared.DTOs.Cashiers;
using DesktopApp.Services;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    public partial class EditCashierWindow : Window
    {
        private readonly EditCashierViewModel _viewModel;

        public UpdateCashierDto? UpdatedCashier { get; private set; }

        public EditCashierWindow(CashierDto cashier, RoleApiService roleApiService)
        {
            InitializeComponent();

            _viewModel = new EditCashierViewModel(cashier, roleApiService);
            DataContext = _viewModel;

            PasswordBox.Password = string.Empty;

            Loaded += EditCashierWindow_Loaded;
        }

        private async void EditCashierWindow_Loaded(object sender, RoutedEventArgs e)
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

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PasswordBox.Password;
            UpdatePasswordBorder();
        }

        private void UpdatePasswordBorder()
        {
            PasswordBorder.BorderBrush =
                string.IsNullOrEmpty(_viewModel.PasswordError)
                    ? System.Windows.Media.Brushes.LightGray
                    : System.Windows.Media.Brushes.Red;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ValidateAll();
            UpdatePasswordBorder();

            if (_viewModel.HasErrors)
                return;

            UpdatedCashier = new UpdateCashierDto
            {
                Lastname = _viewModel.Lastname.Trim(),
                Firstname = _viewModel.Firstname.Trim(),

                Surname = string.IsNullOrWhiteSpace(_viewModel.Surname)
                    ? null
                    : _viewModel.Surname.Trim(),

                Login = _viewModel.Login.Trim(),

                Password = string.IsNullOrWhiteSpace(_viewModel.Password)
                    ? null
                    : _viewModel.Password,

                IdRole = _viewModel.IdRole
            };

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
