
using Shared.DTOs.Clients;
using Shared.Validation;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Windows
{
    public class EditClientViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private readonly Dictionary<string, List<string>> _errors = new();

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

        public EditClientViewModel(ClientDto client)
        {
            _lastname = client.Lastname;
            _firstname = client.Firstname;
            _surname = client.Surname ?? string.Empty;
            _email = client.Email ?? string.Empty;
            _phone = client.Phone;
        }

        private void ValidateProperty(string propertyName)
        {
            var errors = new List<string>();

            switch (propertyName)
            {
                case nameof(Lastname):
                    if (string.IsNullOrWhiteSpace(Lastname))
                        errors.Add("Фамилия обязательна для заполнения.");
                    else if (Lastname.Length > 50)
                        errors.Add("Фамилия не должна превышать 50 символов.");
                    break;

                case nameof(Firstname):
                    if (string.IsNullOrWhiteSpace(Firstname))
                        errors.Add("Имя обязательно для заполнения.");
                    else if (Firstname.Length > 50)
                        errors.Add("Имя не должно превышать 50 символов.");
                    break;

                case nameof(Surname):
                    if (Surname.Length > 50)
                        errors.Add("Отчество не должно превышать 50 символов.");
                    break;

                case nameof(Phone):
                    if (string.IsNullOrWhiteSpace(Phone))
                        errors.Add("Телефон обязателен для заполнения.");
                    else if (Phone.Length > 20)
                        errors.Add("Телефон не должен превышать 20 символов.");
                    break;

                case nameof(Email):
                    if (Email.Length > 100)
                        errors.Add("Email не должен превышать 100 символов.");
                    else
                    {
                        string? emailError = EmailValidator.GetEmailError(Email);

                        if (emailError != null)
                            errors.Add(emailError);
                    }
                    break;
            }

            if (errors.Count > 0)
                _errors[propertyName] = errors;
            else
                _errors.Remove(propertyName);

            OnPropertyChanged(nameof(HasErrors));

            ErrorsChanged?.Invoke(
                this,
                new DataErrorsChangedEventArgs(propertyName));
        }

        private string _lastname = string.Empty;
        public string Lastname
        {
            get => _lastname;
            set
            {
                _lastname = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Lastname));
            }
        }

        private string _firstname = string.Empty;
        public string Firstname
        {
            get => _firstname;
            set
            {
                _firstname = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Firstname));
            }
        }

        private string _surname = string.Empty;
        public string Surname
        {
            get => _surname;
            set
            {
                _surname = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Surname));
            }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Email));
            }
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set
            {
                _phone = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Phone));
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

        public void ValidateAll()
        {
            ValidateProperty(nameof(Lastname));
            ValidateProperty(nameof(Firstname));
            ValidateProperty(nameof(Surname));
            ValidateProperty(nameof(Phone));
            ValidateProperty(nameof(Email));
        }
    }
}
