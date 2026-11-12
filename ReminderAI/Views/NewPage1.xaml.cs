using ReminderAI.Services;
using ReminderAI.Helpers;
using ReminderAI.ViewModels;
namespace ReminderAI.Views;

public partial class NewPage1 : ContentPage
{
	

    public NewPage1()
	{
		InitializeComponent();
		BindingContext = new SignInViewModel();
	}   
}