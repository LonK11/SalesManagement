using DesktopApp.Services;
using Shared.DTOs.Clients;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Pages
{
    public class ClientsViewModel : INotifyPropertyChanged
    {
        private readonly ClientApiService _clientApiService;

        public ObservableCollection<ClientDto> Clients { get; set; } = new();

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
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public ClientsViewModel(ClientApiService clientApiService)
        {
            _clientApiService = clientApiService;
        }

        public async Task LoadClientsAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var clients = await _clientApiService.GetAllAsync();

                Clients.Clear();
                foreach (var client in clients)
                    Clients.Add(client);
            }
            catch
            {
                ErrorMessage = "Не удалось загрузить список клиентов.";
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> CreateClientAsync(CreateClientDto dto)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var client = await _clientApiService.CreateAsync(dto);

                if (client == null)
                {
                    ErrorMessage = "Сервер не вернул созданного клиента.";
                    return false;
                }

                Clients.Add(client);
                return true;
            }
            catch (HttpRequestException ex) when (ex.StatusCode.HasValue)
            {
                ErrorMessage = ex.Message;
                return false;
            }
            catch
            {
                ErrorMessage = "Не удалось создать клиента. Проверьте соединение с сервером.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> UpdateClientAsync(int id, UpdateClientDto dto)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var updatedClient = await _clientApiService.UpdateAsync(id, dto);

                if (updatedClient == null)
                {
                    ErrorMessage = "Сервер не вернул обновлённого клиента.";
                    return false;
                }

                var oldClient = Clients.FirstOrDefault(c => c.Id == id);

                if (oldClient != null)
                    Clients[Clients.IndexOf(oldClient)] = updatedClient;

                return true;
            }
            catch (HttpRequestException ex) when (ex.StatusCode.HasValue)
            {
                ErrorMessage = ex.Message;
                return false;
            }
            catch
            {
                ErrorMessage = "Не удалось создать клиента. Проверьте соединение с сервером.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                await _clientApiService.DeleteAsync(id);

                var client = Clients.FirstOrDefault(c => c.Id == id);
                if (client != null)
                    Clients.Remove(client);

                return true;
            }
            catch (HttpRequestException ex) when (ex.StatusCode.HasValue)
            {
                ErrorMessage = ex.Message;
                return false;
            }
            catch
            {
                ErrorMessage = "Не удалось создать клиента. Проверьте соединение с сервером.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
        public void ReplaceClient(ClientDto updatedClient)
        {
            var oldClient = Clients.FirstOrDefault(c => c.Id == updatedClient.Id);

            if (oldClient != null)
            {
                Clients[Clients.IndexOf(oldClient)] = updatedClient;
            }
        }
    }
}