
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

        private async void EditOrderWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadDataAsync();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.HasError)
                return;

            _viewModel.ValidateAll();

            if (_viewModel.HasErrors)
                return;

            int cashierId = _viewModel.GetCashierId();

            if (cashierId <= 0)
                return;

            UpdatedOrder = new UpdateOrderDto
            {
                Id_Clients = _viewModel.SelectedClient!.Id,
                Id_Cashier = cashierId,
                Id_Product = _viewModel.SelectedProduct!.Id,
                Amount = int.Parse(_viewModel.Quantity)
            };

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
