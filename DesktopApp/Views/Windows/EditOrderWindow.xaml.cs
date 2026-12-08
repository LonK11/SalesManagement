
using DesktopApp.Models;
using DesktopApp.Services;
using DesktopApp.ViewModels.Windows;
using Shared.DTOs.Orders;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    public partial class EditOrderWindow : Window
    {
        private readonly EditOrderViewModel _viewModel;

        public UpdateOrderDto? UpdatedOrder { get; private set; }

        public EditOrderWindow(
            OrderDto order,
            ClientApiService clientApiService,
            ProductApiService productApiService,
            CashierApiService cashierApiService,
            UserSession userSession)
        {
            InitializeComponent();

            _viewModel = new EditOrderViewModel(
                order,
                clientApiService,
                productApiService,
                cashierApiService,
                userSession);

            DataContext = _viewModel;

            Loaded += EditOrderWindow_Loaded;
        }

        private async void EditOrderWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadDataAsync();
        }

        private void SaveButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedClient == null)
            {
                ShowValidationError("Выберите клиента.");
                return;
            }

            if (_viewModel.SelectedProduct == null)
            {
                ShowValidationError("Выберите товар.");
                return;
            }

            if (!int.TryParse(_viewModel.Quantity, out int amount) ||
                amount <= 0)
            {
                ShowValidationError(
                    "Количество должно быть целым числом больше нуля.");
                return;
            }

            int availableAmount = _viewModel.GetAvailableAmount();

            if (amount > availableAmount)
            {
                ShowValidationError(
                    $"Недостаточно товара на складе. Доступно: {availableAmount}.");
                return;
            }

            int cashierId = _viewModel.GetCashierId();

            if (cashierId <= 0)
            {
                ShowValidationError("Не удалось определить кассира.");
                return;
            }

            UpdatedOrder = new UpdateOrderDto
            {
                Id_Clients = _viewModel.SelectedClient.Id,
                Id_Cashier = cashierId,
                Id_Product = _viewModel.SelectedProduct.Id,
                Amount = amount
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
