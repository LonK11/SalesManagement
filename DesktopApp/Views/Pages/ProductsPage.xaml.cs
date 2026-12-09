using DesktopApp.Models;
using DesktopApp.Services;
using DesktopApp.ViewModels.Pages;
using DesktopApp.Views.Windows;
using Shared.DTOs.Products;
using System.Windows.Controls;
using System.Windows;

namespace DesktopApp.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private readonly ProductsViewModel _viewMOdel;
        private readonly UserSession _userSession;
        public ProductsPage(
            ProductApiService productApiService,
            UserSession userSession)
        {
            InitializeComponent();

            _userSession = userSession;

            bool isAdmin = _userSession.RoleName == "Admin";

            AddProductButton.Visibility = isAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;

            EditProductButton.Visibility = isAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;

            DeleteProductButton.Visibility = isAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;

            _userSession = userSession;

            _viewMOdel = new ProductsViewModel(productApiService);

            DataContext = _viewMOdel;

            Loaded += ProductsPage_Loaded;
        }
        private async void ProductsPage_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            await _viewMOdel.LoadProductsAsync();
        }
        private async void AddProductButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var window = new AddProductWindow
            {
                Owner = System.Windows.Window.GetWindow(this)
            };

            if (window.ShowDialog() == true && window.CreatedProduct != null)
            {
                await _viewMOdel.CreateProductAsync(window.CreatedProduct);
            }
        }
        private async void EditProductButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is not ProductDto selectedProduct)
            {
                System.Windows.MessageBox.Show(
                    "Сначала выберите товар для редактирования.",
                    "Внимание",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);

                return;
            }

            var window = new EditProductWindow(selectedProduct)
            {
                Owner = System.Windows.Window.GetWindow(this)
            };

            if (window.ShowDialog() == true && window.UpdatedProduct != null)
            {
                await _viewMOdel.UpdateProductAsync(
                    selectedProduct.Id,
                    window.UpdatedProduct);
            }
        }
        private async void DeleteProductButton_Click(
              object sender,
              System.Windows.RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is not ProductDto selectedProduct)
            {
                System.Windows.MessageBox.Show(
                    "Сначала выберите товар для удаления.",
                    "Внимание",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);

                return;
            }

            var result = System.Windows.MessageBox.Show(
                $"Вы действительно хотите удалить товар «{selectedProduct.Name}»?",
                "Подтверждение удаления",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (result != System.Windows.MessageBoxResult.Yes)
                return;

            bool isDeleted = await _viewMOdel.DeleteProductAsync(selectedProduct.Id);

            if (isDeleted)
            {
                System.Windows.MessageBox.Show(
                    "Товар успешно удалён.",
                    "Удаление",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            else
            {
                System.Windows.MessageBox.Show(
                    _viewMOdel.ErrorMessage,
                    "Ошибка удаления",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
            }
        }
    }
}
