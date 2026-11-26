using ReminderAI.Services;
using ReminderAI.Helpers;
using ReminderAI.ViewModels;
namespace ReminderAI.Views;

public partial class SignIn : ContentPage
{
	
	INavigation
    public SignIn()
	{
		
		InitializeComponent();
		BindingContext = new SignInViewModel(this.Navigation);
	}   
}