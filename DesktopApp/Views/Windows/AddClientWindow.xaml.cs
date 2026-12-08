
using DesktopApp.ViewModels.Windows;
using Shared.DTOs.Clients;
using Shared.Validation;
using System.Net.Mail;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    public partial class AddClientWindow : Window
    {
        private readonly AddClientViewModel _viewModel;

        public CreateClientDto? CreatedClient { get; private set; }

        public AddClientWindow()
        {
            InitializeComponent();

            _viewModel = new AddClientViewModel();
            DataContext = _viewModel;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_viewModel.Lastname))
            {
                ShowValidationError("Введите фамилию клиента.");
                return;
            }

            if (_viewModel.Lastname.Trim().Length > 50)
            {
                ShowValidationError("Фамилия не должна превышать 50 символов.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_viewModel.Firstname))
            {
                ShowValidationError("Введите имя клиента.");
                return;
            }

            if (_viewModel.Firstname.Trim().Length > 50)
            {
                ShowValidationError("Имя не должно превышать 50 символов.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(_viewModel.Surname) &&
                 _viewModel.Surname.Trim().Length > 50)
            {
                ShowValidationError("Отчество не должно превышать 50 символов.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_viewModel.Phone))
            {
                ShowValidationError("Введите номер телефона.");
                return;
            }

            if (_viewModel.Phone.Trim().Length > 20)
            {
                ShowValidationError("Номер телефона не должен превышать 20 символов.");
                return;
            }

            if (_viewModel.Email.Trim().Length > 100)
            {
                ShowValidationError("Email не должен превышать 100 символов.");
                return;
            }

            string? emailError = EmailValidator.GetEmailError(_viewModel.Email);

            if (emailError != null)
            {
                ShowValidationError(emailError);
                return;
            }

            CreatedClient = new CreateClientDto
            {
                Lastname = _viewModel.Lastname.Trim(),
                Firstname = _viewModel.Firstname.Trim(),
                Surname = string.IsNullOrWhiteSpace(_viewModel.Surname)
                    ? null
                    : _viewModel.Surname.Trim(),
                Phone = _viewModel.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(_viewModel.Email)
                    ? null
                    : _viewModel.Email.Trim()
            };

            DialogResult = true;
        }

        private static void ShowValidationError(string message)
        {
            MessageBox.Show(
                message,
                "Ошибка ввода",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}
