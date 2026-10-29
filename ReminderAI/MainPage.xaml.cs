namespace ReminderAI
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        void OnSignInButtonClicked(object sender, EventArgs e)
        {
            var visBtn = sender as Button;
            if (PasswordEntry.IsPassword)
                visBtn!.Text = FontHelper.CLOSED_EYE_ICON;
            else
                visBtn!.Text = FontHelper.OPEN_EYE_ICON;

            PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        }


    }
}
