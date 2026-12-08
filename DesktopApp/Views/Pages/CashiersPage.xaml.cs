
using DesktopApp.Services;
using DesktopApp.ViewModels.Pages;
using DesktopApp.Views.Windows;
using Shared.DTOs.Cashiers;
using System.Windows;
using System.Windows.Controls;

namespace DesktopApp.Views
{
    public partial class CashiersPage : Page
    {
        private readonly CashiersViewModel _viewModel;
        private readonly RoleApiService _roleApiService;

        public CashiersPage(
            CashierApiService cashierApiService,
            RoleApiService roleApiService)
        {
            InitializeComponent();

            _roleApiService = roleApiService;

            _viewModel = new CashiersViewModel(cashierApiService);
            DataContext = _viewModel;

            Loaded += CashiersPage_Loaded;
        }

        private async void CashiersPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadCashiersAsync();
        }

        private async void AddCashierButton_Click(
            object sender, RoutedEventArgs e)
        {
            var window = new AddCashierWindow(_roleApiService)
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true &&
                window.CreatedCashier != null)
            {
                await _viewModel.CreateCashierAsync(
                    window.CreatedCashier);
            }
        }

        private async void EditCashierButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (CashiersDataGrid.SelectedItem is not CashierDto selectedCashier)
            {
                MessageBox.Show(
                    "Сначала выберите кассира для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            var window = new EditCashierWindow(
                selectedCashier,
                _roleApiService)
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true &&
                window.UpdatedCashier != null)
            {
                await _viewModel.UpdateCashierAsync(
                    selectedCashier.Id,
                    window.UpdatedCashier);
            }
        }

        private async void DeleteCashierButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (CashiersDataGrid.SelectedItem is not CashierDto selectedCashier)
            {
                MessageBox.Show(
                    "Сначала выберите кассира для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить кассира «{selectedCashier.Lastname} {selectedCashier.Firstname}»?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            bool isDeleted = await _viewModel.DeleteCashierAsync(
                selectedCashier.Id);

            if (isDeleted)
            {
                MessageBox.Show(
                    "Кассир успешно удалён.",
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
