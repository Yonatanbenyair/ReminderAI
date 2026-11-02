namespace ReminderAI.Views;

public partial class NewPage1 : ContentPage
{
	private bool _entryAsPassword;
	private string _userName;
	private string _password;

	public string UserName
	{
		get => _userName;
		set
		{
			if (_userName != value)
			{
				_userName = value;
				OnPropertyChanged();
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



    public NewPage1()
	{
		InitializeComponent();
		BindingContext = this;
		EntryAsPassword = true; // Set the initial state of the Entry as password
    }

    private void TogglePasswordButton_Clicked(object sender, EventArgs e)
    {
        var visBtn = sender as Button;
        if (PasswordEntry.IsPassword)
            visBtn!.Text = FontHelper.CLOSED_EYE_ICON;
        else
            visBtn!.Text = FontHelper.OPEN_EYE_ICON;
        EntryAsPassword = !EntryAsPassword;
    }
}