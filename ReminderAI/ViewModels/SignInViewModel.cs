using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using ReminderAI.Services;
using ReminderAI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReminderAI.ViewModels
{
    internal class SignInViewModel : ObservableObject
    {
        private bool _entryAsPassword;
        private string _userName;
        private string _password;
        private bool _isDebugMode = true; // Set this to false in production
        private bool _isMessageLableVisible;
        private string _messageText;
        private Color _messageColor;
        private bool isDebugMode => true;
        private DBMokup? _dBMokup;

        public bool IsSignInButtonEnable
        {
            get => !(string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(UserPassword));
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
                    OnPropertyChanged(nameof(IsSignInButtonEnable));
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
                    OnPropertyChanged(nameof(IsSignInButtonEnable));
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

        public ICommand ShowPasswordCommand { get; }
        public ICommand SignInCommand { get; }
        
        public SignInViewModel()
        {
            ShowPasswordCommand = new Command(OnTogglePasswordButton_Clicked);
            SignInCommand = new Command(OnSignInButtonClicked);
        }

        void OnTogglePasswordButton_Clicked()
        {
            //var visBtn = sender as Button;
            //if (EntryAsPassword)
            //    visBtn!.Text = FontHelper.CLOSED_EYE_ICON;
            //else
            //    visBtn!.Text = FontHelper.OPEN_EYE_ICON;
            //EntryAsPassword = !EntryAsPassword;
        }

        void OnSignInButtonClicked()
        {
            //var btn = sender as Button;


            //if (_dbMokup.isExist(UserName, UserPassword))
            //{
            //    MessageText = MessagesHelper.SIGNINSUCCESSMESSAGE;
            //    MessageColor = Colors.Green;
            //    //Show a success message or navigate to the next page
            //}
            //else
            //{
            //    MessageText = MessagesHelper.SIGNINERRORMESSAGE;
            //    MessageColor = Colors.Red;
            //    //DisplayAlert("Error", "Invalid username or password.", "OK");
            //}
            //IsMessageLableVisible = true;
        }
    }
}
