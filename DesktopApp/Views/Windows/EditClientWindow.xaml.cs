
using DesktopApp.Services;
using DesktopApp.ViewModels.Windows;
using Shared.DTOs.Clients;
using System.Net.Http;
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
            _viewModel.ValidateAll();

            if (_viewModel.HasErrors)
                return;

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
                    ShowValidationError(
                        "Сервер не вернул обновлённые данные клиента.");
                    return;
                }

                UpdatedClient = result;
                DialogResult = true;
            }
            catch (HttpRequestException ex)
            {
                ShowValidationError(ex.Message);
            }
            catch
            {
                ShowValidationError(
                    "Не удалось обновить клиента. Проверьте подключение к серверу.");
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
