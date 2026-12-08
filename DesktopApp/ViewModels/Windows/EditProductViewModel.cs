using Shared.DTOs.Products;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Windows
{
    public class EditProductViewModel : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        private string _amount = string.Empty;
        public string Amount
        {
            get => _amount;
            set
            {
                _amount = value;
                OnPropertyChanged();
            }
        }

        private string _sum = string.Empty;
        public string Sum
        {
            get => _sum;
            set
            {
                _sum = value;
                OnPropertyChanged();
            }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        private byte[] _photo = Array.Empty<byte>();
        public byte[] Photo
        {
            get => _photo;
            set
            {
                _photo = value;
                OnPropertyChanged();
            }
        }

        private string _photoName = "Новое фото не выбрано";
        public string PhotoName
        {
            get => _photoName;
            set
            {
                _photoName = value;
                OnPropertyChanged();
            }
        }

        public EditProductViewModel(ProductDto product)
        {
            Name = product.Name;
            Amount = product.Amount.ToString();
            Sum = product.Sum.ToString();
            Description = product.Description;

            PhotoName = product.Photo.Length > 0
                ? "Текущая фотография сохранена"
                : "Фотография отсутствует";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}