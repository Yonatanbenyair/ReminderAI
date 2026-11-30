using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using ReminderAI.Helpers;
using ReminderAI.ViewModels;

namespace ReminderAI.Views;

public partial class SignUp : ContentPage
{
    public SignUp()
    {
        InitializeComponent();
        BindingContext = new SignUpViewModel(this.Navigation);
    }
}