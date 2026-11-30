using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReminderAI.Helpers;
using System.Windows.Input;

namespace ReminderAI.ViewModels
{
    public partial class SignUpViewModel : ObservableObject
    {
        private string? _firstName;
        private string? _lastName;
        private string? _email;
        private string? _password;
        private string? _mobile;
        private bool _entryAsPassword;
        private string? _passwordIconCode;
        private INavigation _navigation;

        public ICommand ShowPasswordCommand { get; }
        public ICommand SignUpCommand { get; }

        public SignUpViewModel(INavigation navigation)
        {
            _navigation = navigation;
            EntryAsPassword = true;
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
            ShowPasswordCommand = new Command(TogglePasswordButton);
            SignUpCommand = new Command(SignUp, Validate);
        }

        private void TogglePasswordButton()
        {
            PasswordIconCode = EntryAsPassword ? FontHelper.OPEN_EYE_ICON : FontHelper.CLOSED_EYE_ICON;
            EntryAsPassword = !EntryAsPassword;
        }

        private async void SignUp()
        {
            // Register user into DB
            // Save User to Current User
            // Go to Main Page
            await Toast.Make("SignUp new user", ToastDuration.Short, 14).Show();
        }

        private bool Validate()
        {
            var fnameOK = !string.IsNullOrEmpty(FirstName);
            var lnameOK = !string.IsNullOrEmpty(LastName);
            var emailOK = !string.IsNullOrEmpty(UserEmail);
            var passOK = !string.IsNullOrEmpty(UserPassword) && UserPassword.Length > 5;
            var mobileOK = !string.IsNullOrEmpty(Mobile) && Mobile.Length == 10;

            return fnameOK && lnameOK && emailOK && passOK && mobileOK;
        }

        [RelayCommand]
        private async Task GoToSignIn()
        {
            // Navigate to the SignUp page
            await _navigation.PushAsync(new Views.SignIn());
        }

        public string? FirstName
        {
            get => _firstName;
            set
            {
                if (_firstName != value)
                {
                    _firstName = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public string? LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public string? UserEmail
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public string? UserPassword
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(UserPassword));
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public string? Mobile
        {
            get => _mobile;
            set
            {
                if (_mobile != value)
                {
                    _mobile = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set
            {
                if (_entryAsPassword != value)
                {
                    _entryAsPassword = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? PasswordIconCode
        {
            get => _passwordIconCode;
            set
            {
                if (_passwordIconCode != value)
                {
                    _passwordIconCode = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}