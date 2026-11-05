using ReminderAI.Service;

namespace ReminderAI.Views;

public partial class NewPage1 : ContentPage
{
	private bool _entryAsPassword;
	private string _userName;
	private string _password;
	private bool _isDebugMode = true; // Set this to false in production
	private DBMokup _dbMokup;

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

    public NewPage1()
	{
		InitializeComponent();
		BindingContext = this;
		EntryAsPassword = true; // Set the initial state of the Entry as password

		_dbMokup = new DBMokup();

		if(_isDebugMode)
		{
			UserName = "Yonatan";
			UserPassword = "password123";
        }
    }

    private void TogglePasswordButton_Clicked(object sender, EventArgs e)
    {
        var visBtn = sender as Button;
        if (EntryAsPassword)
            visBtn!.Text = FontHelper.CLOSED_EYE_ICON;
        else
            visBtn!.Text = FontHelper.OPEN_EYE_ICON;
        EntryAsPassword = !EntryAsPassword;
    }

    private void Button_Clicked(object sender, EventArgs e)
    {

    }
}