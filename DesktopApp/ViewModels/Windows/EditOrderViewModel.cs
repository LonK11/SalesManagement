using DesktopApp.Models;
using DesktopApp.Services;
using Shared.DTOs.Cashiers;
using Shared.DTOs.Clients;
using Shared.DTOs.Orders;
using Shared.DTOs.Products;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Windows
{
    public class EditOrderViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private readonly ClientApiService _clientApiService;
        private readonly ProductApiService _productApiService;
        private readonly CashierApiService _cashierApiService;
        private readonly UserSession _userSession;
        private readonly OrderDto _originalOrder;

        private readonly Dictionary<string, List<string>> _errors = new();

        public ObservableCollection<ClientDto> Clients { get; set; } = new();
        public ObservableCollection<ProductDto> Products { get; set; } = new();
        public ObservableCollection<CashierDto> Cashiers { get; set; } = new();

        public bool IsAdmin => _userSession.RoleName == "Admin";

        private ClientDto? _selectedClient;
        public ClientDto? SelectedClient
        {
            get => _selectedClient;
            set
            {
                if (_selectedClient == value)
                    return;

                _selectedClient = value;
                OnPropertyChanged();
                ValidateProperty(nameof(SelectedClient));
            }
        }

        private ProductDto? _selectedProduct;
        public ProductDto? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                if (_selectedProduct == value)
                    return;

                _selectedProduct = value;
                OnPropertyChanged();

                ValidateProperty(nameof(SelectedProduct));
                ValidateProperty(nameof(Quantity));

                OnPropertyChanged(nameof(AvailableAmount));
            }
        }

        private CashierDto? _selectedCashier;
        public CashierDto? SelectedCashier
        {
            get => _selectedCashier;
            set
            {
                if (_selectedCashier == value)
                    return;

                _selectedCashier = value;
                OnPropertyChanged();
                ValidateProperty(nameof(SelectedCashier));
            }
        }

        private string _quantity = "1";
        public string Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity == value)
                    return;

                _quantity = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Quantity));
            }
        }

        public int AvailableAmount => GetAvailableAmount();

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage == value)
                    return;

                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading == value)
                    return;

                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public bool HasErrors => _errors.Count > 0;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public EditOrderViewModel(
            OrderDto order,
            ClientApiService clientApiService,
            ProductApiService productApiService,
            CashierApiService cashierApiService,
            UserSession userSession)
        {
            _originalOrder = order;
            _clientApiService = clientApiService;
            _productApiService = productApiService;
            _cashierApiService = cashierApiService;
            _userSession = userSession;

            _quantity = order.Amount.ToString();
        }

        public async Task LoadDataAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var clients = await _clientApiService.GetAllAsync();
                var products = await _productApiService.GetAllAsync();

                Clients.Clear();
                Products.Clear();

                foreach (var client in clients)
                    Clients.Add(client);

                foreach (var product in products)
                    Products.Add(product);

                if (IsAdmin)
                {
                    var cashiers = await _cashierApiService.GetAllAsync();

                    Cashiers.Clear();

                    foreach (var cashier in cashiers)
                        Cashiers.Add(cashier);

                    SelectedCashier = Cashiers.FirstOrDefault(
                        c => c.Id == _originalOrder.Id_Cashier);
                }

                SelectedClient = Clients.FirstOrDefault(
                    c => c.Id == _originalOrder.Id_Clients);

                SelectedProduct = Products.FirstOrDefault(
                    p => p.Id == _originalOrder.Id_Product);

                if (SelectedClient == null ||
                    SelectedProduct == null ||
                    (IsAdmin && SelectedCashier == null))
                {
                    ErrorMessage = "Не удалось загрузить данные текущего заказа.";
                }

                OnPropertyChanged(nameof(AvailableAmount));

                ValidateAll();
            }
            catch
            {
                ErrorMessage = "Не удалось загрузить данные для редактирования заказа.";
            }
            finally
            {
                IsLoading = false;
            }
        }

        public void ValidateAll()
        {
            ValidateProperty(nameof(SelectedClient));
            ValidateProperty(nameof(SelectedProduct));
            ValidateProperty(nameof(Quantity));

            if (IsAdmin)
                ValidateProperty(nameof(SelectedCashier));
        }

        private void ValidateProperty(string propertyName)
        {
            var errors = new List<string>();

            switch (propertyName)
            {
                case nameof(SelectedClient):
                    if (SelectedClient == null)
                        errors.Add("Выберите клиента.");
                    break;

                case nameof(SelectedProduct):
                    if (SelectedProduct == null)
                        errors.Add("Выберите товар.");
                    break;

                case nameof(SelectedCashier):
                    if (IsAdmin && SelectedCashier == null)
                        errors.Add("Выберите кассира.");
                    break;

                case nameof(Quantity):
                    if (!int.TryParse(Quantity, out int amount) || amount <= 0)
                    {
                        errors.Add("Количество должно быть целым числом больше нуля.");
                    }
                    else if (amount > GetAvailableAmount())
                    {
                        errors.Add($"Недостаточно товара на складе. Доступно: {GetAvailableAmount()}.");
                    }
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

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.Values.SelectMany(errors => errors);

            return _errors.TryGetValue(propertyName, out var errors)
                ? errors
                : Enumerable.Empty<string>();
        }

        public int GetCashierId()
        {
            return IsAdmin
                ? SelectedCashier?.Id ?? 0
                : _userSession.Id;
        }

        public int GetAvailableAmount()
        {
            if (SelectedProduct == null)
                return 0;

            int available = SelectedProduct.Amount;

            if (SelectedProduct.Id == _originalOrder.Id_Product)
                available += _originalOrder.Amount;

            return available;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}