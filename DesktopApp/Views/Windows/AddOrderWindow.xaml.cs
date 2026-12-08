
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
            if (_viewModel.HasError)
                return;

            _viewModel.ValidateAll();

            if (_viewModel.HasErrors)
                return;

            int cashierId = _viewModel.GetCashierId();

            if (cashierId <= 0)
                return;

            CreatedOrder = new CreateOrderDto
            {
                Id_Clients = _viewModel.SelectedClient!.Id,
                Id_Cashier = cashierId,
                Id_Product = _viewModel.SelectedProduct!.Id,
                Amount = int.Parse(_viewModel.Quantity)
            };

            DialogResult = true;
        }
    }
}
