
using DesktopApp.Models;
using DesktopApp.Services;
using DesktopApp.ViewModels.Pages;
using DesktopApp.Views.Windows;
using Shared.DTOs.Orders;
using System.Windows;
using System.Windows.Controls;

namespace DesktopApp.Views
{
    public partial class OrdersPage : Page
    {
        private readonly OrdersViewModel _viewModel;

        private readonly ClientApiService _clientApiService;
        private readonly ProductApiService _productApiService;
        private readonly CashierApiService _cashierApiService;
        private readonly UserSession _userSession;

        public OrdersPage(
            OrderApiService orderApiService,
            ClientApiService clientApiService,
            ProductApiService productApiService,
            CashierApiService cashierApiService,
            UserSession userSession)
        {
            InitializeComponent();

            _clientApiService = clientApiService;
            _productApiService = productApiService;
            _cashierApiService = cashierApiService;
            _userSession = userSession;

            OrdersDataGrid.Columns[7].Visibility =
                _userSession.RoleName == "Admin"
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            _viewModel = new OrdersViewModel(orderApiService);
            DataContext = _viewModel;

            Loaded += OrdersPage_Loaded;
        }

        private async void OrdersPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadOrdersAsync();
        }

        private async void AddOrderButton_Click(
            object sender, RoutedEventArgs e)
        {
            var window = new AddOrderWindow(
                _clientApiService,
                _productApiService,
                _cashierApiService,
                _userSession)
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true &&
                window.CreatedOrder != null)
            {
                bool isCreated = await _viewModel.CreateOrderAsync(
                    window.CreatedOrder);

                if (isCreated)
                {
                    MessageBox.Show(
                        "Заказ успешно создан.",
                        "Создание заказа",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        _viewModel.ErrorMessage,
                        "Ошибка создания",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }

        private async void EditOrderButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement button ||
                button.DataContext is not OrderDto order)
                return;

            var window = new EditOrderWindow(
                order,
                _clientApiService,
                _productApiService,
                _cashierApiService,
                _userSession)
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() != true ||
                window.UpdatedOrder == null)
                return;

            bool isUpdated = await _viewModel.UpdateOrderAsync(
                order.Id,
                window.UpdatedOrder);

            if (isUpdated)
            {
                MessageBox.Show(
                    "Заказ успешно обновлён!",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    _viewModel.ErrorMessage,
                    "Ошибка обновления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private async void DeleteOrderButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not OrderDto order)
                return;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить заказ №{order.Id}?",
                "Удаление заказа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            bool isDeleted = await _viewModel.DeleteOrderAsync(order.Id);

            if (isDeleted)
            {
                MessageBox.Show(
                    "Заказ успешно удалён. Остаток товара восстановлен.",
                    "Удаление заказа",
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
