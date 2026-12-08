
using DesktopApp.Models;
using DesktopApp.Services;
using DesktopApp.ViewModels.Windows;
using Shared.DTOs.Orders;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    public partial class AddOrderWindow : Window
    {
        private readonly AddOrderViewModel _viewModel;

        public CreateOrderDto? CreatedOrder { get; private set; }

        public AddOrderWindow(
            ClientApiService clientApiService,
            ProductApiService productApiService,
            CashierApiService cashierApiService,
            UserSession userSession)
        {
            InitializeComponent();

            _viewModel = new AddOrderViewModel(
                clientApiService,
                productApiService,
                cashierApiService,
                userSession);

            DataContext = _viewModel;

            Loaded += AddOrderWindow_Loaded;
        }

        private async void AddOrderWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadDataAsync();
        }

        private void CreateButton_Click(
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

            if (amount > _viewModel.SelectedProduct.Amount)
            {
                ShowValidationError(
                    $"Недостаточно товара на складе. Доступно: {_viewModel.SelectedProduct.Amount}.");
                return;
            }

            int cashierId = _viewModel.GetCashierId();

            if (cashierId <= 0)
            {
                ShowValidationError("Не удалось определить кассира.");
                return;
            }

            CreatedOrder = new CreateOrderDto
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
