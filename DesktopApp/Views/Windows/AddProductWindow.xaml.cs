using DesktopApp.ViewModels.Windows;
using Microsoft.Win32;
using Shared.DTOs.Products;
using System.IO;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddProductWindow.xaml
    /// </summary>
    public partial class AddProductWindow : Window
    {
        private readonly AddProductViewModel _viewModel;
        public CreateProductDto? CreatedProduct { get; private set; }
        public AddProductWindow()
        {
            InitializeComponent();

            _viewModel = new AddProductViewModel();
            DataContext = _viewModel;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(_viewModel.Amount, out int amount) || amount < 0)
            {
                MessageBox.Show(
                    "Введите корректное неотрицательное количество товара.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(_viewModel.Sum, out decimal sum) || sum < 0)
            {
                MessageBox.Show(
                    "Введите корректную неотрицательную стоимость товара.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            CreatedProduct = new CreateProductDto
            {
                Name = _viewModel.Name.Trim(),
                Amount = amount,
                Sum = sum,
                Photo = _viewModel.Photo,
                Description = _viewModel.Description.Trim()
            };

            DialogResult = true;
        }
        private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите фотографию товара",
                Filter = "Файлы изображений|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                _viewModel.Photo = File.ReadAllBytes(dialog.FileName);
                _viewModel.PhotoName = Path.GetFileName(dialog.FileName);
            }
        }
    }
}
