using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using ReminderAI.Services;
using ReminderAI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace ReminderAI.ViewModels
{
    public partial class SignInViewModel : ObservableObject
    {
        INavigation _navigation;
        private bool _entryAsPassword;
        private string _userName;
        private string _password;
        private bool _isDebugMode = true; // Set this to false in production
        private bool _isMessageLableVisible;
        private string _messageText;
        private Color _messageColor;
        private string _togglePasswordButtonText;
        private DBMokup? _dBMokup;

        #region Properties
        public string TogglePasswordButtonText
        {
            get => _togglePasswordButtonText;
            set
            {
                if (_togglePasswordButtonText != value)
                {
                    _togglePasswordButtonText = value;
                    OnPropertyChanged(nameof(TogglePasswordButtonText));
                }
            }
        }
        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged(nameof(UserName));
                    (SignInCommand as Command)!.ChangeCanExecute();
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
        public string UserPassword
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(UserPassword));
                    (SignInCommand as Command)!.ChangeCanExecute();
                }
            }
        }
        public bool IsMessageLableVisible
        {
            get => _isMessageLableVisible;
            set
            {
                if (_isMessageLableVisible != value)
                {
                    _isMessageLableVisible = value;
                    OnPropertyChanged(nameof(IsMessageLableVisible));
                }
            }
        }
        public string MessageText
        {
            get => _messageText;
            set
            {
                if (_messageText != value)
                {
                    _messageText = value;
                    OnPropertyChanged(nameof(MessageText));
                }
            }
        }
        public Color MessageColor
        {
            get => _messageColor;
            set
            {
                if (_messageColor != value)
                {
                    _messageColor = value;
                    OnPropertyChanged(nameof(MessageColor));
                }
            }
        }


        // ICommand properties for the buttons
        public ICommand ShowPasswordCommand { get; }
        public ICommand SignInCommand { get; }
        #endregion

        #region Methods
        public SignInViewModel(INavigation navigation)
        {
            ShowPasswordCommand = new Command(OnTogglePasswordButton_Clicked);
            //ShowPasswordCommand= new Command(() =>
            //{
            //    if(EntryAsPassword)
            //        TogglePasswordButtonText = FontHelper.CLOSED_EYE_ICON;
            //    else
            //        TogglePasswordButtonText = FontHelper.OPEN_EYE_ICON;
            //    EntryAsPassword = !EntryAsPassword;

            //});
            SignInCommand = new Command(OnSignInButtonClicked, CanSignIn);

            TogglePasswordButtonText = FontHelper.OPEN_EYE_ICON;
            EntryAsPassword = true; // Set the initial state of the Entry as password
            _dBMokup = new DBMokup();
            _navigation = navigation;

            if (_isDebugMode)
            {
                UserName = "yonatan";
                UserPassword = "password123";
            }             
        }

        [RelayCommand]
        private async Task GoToSignUp()
        {
            // Navigate to the SignUp page
            await _navigation.PushAsync(new Views.SignUp());
        }

        void OnTogglePasswordButton_Clicked()
        {
            TogglePasswordButtonText = EntryAsPassword ? FontHelper.OPEN_EYE_ICON : FontHelper.CLOSED_EYE_ICON;
            EntryAsPassword = !EntryAsPassword;
        }

        void OnSignInButtonClicked()
        {
            if (_dBMokup!.IsExist(UserName, UserPassword))
            {
                MessageText = MessagesHelper.SIGNINSUCCESSMESSAGE;
                MessageColor = Colors.Green;
                //Show a success message or navigate to the next page
            }
            else
            {
                MessageText = MessagesHelper.SIGNINERRORMESSAGE;
                MessageColor = Colors.Red;
                //DisplayAlert("Error", "Invalid username or password.", "OK");
            }
            IsMessageLableVisible = true;
        }

        private bool CanSignIn()
        {
            return !string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(UserPassword);
        }
        #endregion
    }
}
