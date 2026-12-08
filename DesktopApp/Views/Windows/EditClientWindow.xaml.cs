
using DesktopApp.Services;
using DesktopApp.ViewModels.Windows;
using Shared.DTOs.Clients;
using Shared.Validation;
using System.Net.Http;
using System.Net.Mail;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    public partial class EditClientWindow : Window
    {
        private readonly EditClientViewModel _viewModel;
        private readonly ClientApiService _clientApiService;
        private readonly int _clientId;

        public ClientDto? UpdatedClient { get; private set; }

        public EditClientWindow(
            ClientDto client,
            ClientApiService clientApiService)
        {
            InitializeComponent();

            _clientId = client.Id;
            _clientApiService = clientApiService;

            _viewModel = new EditClientViewModel(client);
            DataContext = _viewModel;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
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

            if (_viewModel.Surname.Trim().Length > 50)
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

            string? emailError = EmailValidator.GetEmailError(_viewModel.Email);

            if (emailError != null)
            {
                ShowValidationError(emailError);
                return;
            }

            var dto = new UpdateClientDto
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

            try
            {
                var result = await _clientApiService.UpdateAsync(_clientId, dto);

                if (result == null)
                {
                    ShowValidationError("Сервер не вернул обновлённые данные клиента.");
                    return;
                }

                UpdatedClient = result;
                DialogResult = true;
            }
            catch (HttpRequestException ex)
            {
                ShowValidationError(
                    ex.Message
                );
            }
            catch
            {
                ShowValidationError(
                    "Не удалось обновить клиента. Проверьте подключение к серверу."
                );
            }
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
