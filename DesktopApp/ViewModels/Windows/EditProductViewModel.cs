
using Shared.DTOs.Products;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Windows
{
    public class EditProductViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private readonly Dictionary<string, List<string>> _errors = new();

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Name));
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
                ValidateProperty(nameof(Amount));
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
                ValidateProperty(nameof(Sum));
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
                ValidateProperty(nameof(Description));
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
            _name = product.Name;
            _amount = product.Amount.ToString();
            _sum = product.Sum.ToString();
            _description = product.Description;

            _photoName = product.Photo.Length > 0
                ? "Текущая фотография сохранена"
                : "Фотография отсутствует";
        }

        public bool HasErrors => _errors.Count > 0;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return Enumerable.Empty<string>();

            return _errors.TryGetValue(propertyName, out var errors)
                ? errors
                : Enumerable.Empty<string>();
        }

        private void ValidateProperty(string propertyName)
        {
            var errors = new List<string>();

            switch (propertyName)
            {
                case nameof(Name):
                    if (string.IsNullOrWhiteSpace(Name))
                        errors.Add("Введите название товара.");
                    break;

                case nameof(Amount):
                    if (!int.TryParse(Amount, out int amount))
                        errors.Add("Введите целое число.");
                    else if (amount < 0)
                        errors.Add("Количество не может быть отрицательным.");
                    break;

                case nameof(Sum):
                    if (!decimal.TryParse(Sum, out decimal sum))
                        errors.Add("Введите корректную стоимость.");
                    else if (sum < 0)
                        errors.Add("Стоимость не может быть отрицательной.");
                    break;

                case nameof(Description):
                    if (string.IsNullOrWhiteSpace(Description))
                        errors.Add("Введите описание товара.");
                    break;
            }

            if (errors.Count > 0)
                _errors[propertyName] = errors;
            else
                _errors.Remove(propertyName);

            ErrorsChanged?.Invoke(
                this,
                new DataErrorsChangedEventArgs(propertyName));

            OnPropertyChanged(nameof(HasErrors));
        }

        public void ValidateAll()
        {
            ValidateProperty(nameof(Name));
            ValidateProperty(nameof(Amount));
            ValidateProperty(nameof(Sum));
            ValidateProperty(nameof(Description));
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
