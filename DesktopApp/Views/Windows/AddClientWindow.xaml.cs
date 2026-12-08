
using DesktopApp.ViewModels.Windows;
using Shared.DTOs.Clients;
using Shared.Validation;
using System.Windows;

namespace DesktopApp.Views.Windows
{
    public partial class AddClientWindow : Window
    {
        private readonly AddClientViewModel _viewModel;

        public CreateClientDto? CreatedClient { get; private set; }

        public AddClientWindow()
        {
            InitializeComponent();

            _viewModel = new AddClientViewModel();
            DataContext = _viewModel;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ValidateAll();

            if (_viewModel.HasErrors)
                return;

            CreatedClient = new CreateClientDto
            {
                Lastname = _viewModel.Lastname.Trim(),
                Firstname = _viewModel.Firstname.Trim(),
                Surname = string.IsNullOrWhiteSpace(_viewModel.Surname)
                    ? null
                    : _viewModel.Surname.Trim(),
                Phone = _viewModel.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(_viewModel.Email)
                    ? null
                    : _viewModel.Email.Trim()
            };

            DialogResult = true;
        }
    }
}
