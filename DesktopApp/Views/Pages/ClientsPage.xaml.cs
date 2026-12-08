using DesktopApp.Views.Windows;
using DesktopApp.Services;
using DesktopApp.ViewModels.Pages;
using Shared.DTOs.Clients;
using System.Windows;
using System.Windows.Controls;

namespace DesktopApp.Views
{
    public partial class ClientsPage : Page
    {
        private readonly ClientsViewModel _viewModel;
        private ClientApiService _clientApiService;

        public ClientsPage(ClientApiService clientApiService)
        {
            InitializeComponent();

            _clientApiService = clientApiService;

            _viewModel = new ClientsViewModel(clientApiService);
            DataContext = _viewModel;

            Loaded += ClientsPage_Loaded;
        }

        private async void ClientsPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadClientsAsync();
        }

        private async void AddClientButton_Click(
            object sender, RoutedEventArgs e)
        {
            var window = new AddClientWindow
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true &&
                window.CreatedClient != null)
            {
                await _viewModel.CreateClientAsync(window.CreatedClient);
            }
        }

        private void EditClientButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is not ClientDto selectedClient)
            {
                MessageBox.Show("Выберите клиента для редактирования.");
                return;
            }

            var window = new EditClientWindow(
                selectedClient,
                _clientApiService)
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true && window.UpdatedClient != null)
            {
                _viewModel.ReplaceClient(window.UpdatedClient);
            }
        }

        private async void DeleteClientButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is not ClientDto selectedClient)
            {
                MessageBox.Show(
                    "Сначала выберите клиента для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить клиента «{selectedClient.Lastname} {selectedClient.Firstname}»?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            bool isDeleted = await _viewModel.DeleteClientAsync(selectedClient.Id);

            if (isDeleted)
            {
                MessageBox.Show(
                    "Клиент успешно удалён.",
                    "Удаление",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    _viewModel.ErrorMessage,
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}
