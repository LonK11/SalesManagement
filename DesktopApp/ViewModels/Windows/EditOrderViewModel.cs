
using DesktopApp.Models;
using DesktopApp.Services;
using Shared.DTOs.Cashiers;
using Shared.DTOs.Clients;
using Shared.DTOs.Orders;
using Shared.DTOs.Products;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Windows
{
    public class EditOrderViewModel : INotifyPropertyChanged
    {
        private readonly ClientApiService _clientApiService;
        private readonly ProductApiService _productApiService;
        private readonly CashierApiService _cashierApiService;
        private readonly UserSession _userSession;
        private readonly OrderDto _originalOrder;

        public ObservableCollection<ClientDto> Clients { get; set; } = new();
        public ObservableCollection<ProductDto> Products { get; set; } = new();
        public ObservableCollection<CashierDto> Cashiers { get; set; } = new();

        public bool IsAdmin => _userSession.RoleName == "Admin";

        private ClientDto? _selectedClient;
        public ClientDto? SelectedClient
        {
            get => _selectedClient;
            set { _selectedClient = value; OnPropertyChanged(); }
        }

        private ProductDto? _selectedProduct;
        public ProductDto? SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

        private CashierDto? _selectedCashier;
        public CashierDto? SelectedCashier
        {
            get => _selectedCashier;
            set { _selectedCashier = value; OnPropertyChanged(); }
        }

        private string _quantity = "1";
        public string Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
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
            set { _isLoading = value; OnPropertyChanged(); }
        }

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

            Quantity = order.Amount.ToString();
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
