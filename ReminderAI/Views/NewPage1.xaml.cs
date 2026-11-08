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
		EntryAsPassword = true; // Set the initial state of the Entry as password

		_dbMokup = new DBMokup();

		if(_isDebugMode)
		{
			UserName = "yonatan";
			UserPassword = "password123";
        }
    }

    
}