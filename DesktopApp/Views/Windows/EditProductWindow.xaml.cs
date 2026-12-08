using DesktopApp.ViewModels.Windows;
using Microsoft.Win32;
using Shared.DTOs.Products;
using System.IO;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для EditProductWindow.xaml
    /// </summary>
    public partial class EditProductWindow : Window
    {
        private readonly EditProductViewModel _viewModel;

        public UpdateProductDto? UpdatedProduct { get; private set; }

        public EditProductWindow(ProductDto product)
        {
            InitializeComponent();

            _viewModel = new EditProductViewModel(product);
            DataContext = _viewModel;
        }

        private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите новую фотографию товара",
                Filter = "Файлы изображений|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                _viewModel.Photo = File.ReadAllBytes(dialog.FileName);
                _viewModel.PhotoName = System.IO.Path.GetFileName(dialog.FileName);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_viewModel.Name))
            {
                MessageBox.Show("Введите название товара.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(_viewModel.Amount, out int amount) || amount < 0)
            {
                MessageBox.Show("Введите корректное неотрицательное количество товара.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(_viewModel.Sum, out decimal sum) || sum < 0)
            {
                MessageBox.Show("Введите корректную неотрицательную стоимость товара.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_viewModel.Description))
            {
                MessageBox.Show("Введите описание товара.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UpdatedProduct = new UpdateProductDto
            {
                Name = _viewModel.Name.Trim(),
                Amount = amount,
                Sum = sum,
                Photo = _viewModel.Photo,
                Description = _viewModel.Description.Trim()
            };

            DialogResult = true;
        }
    }
}