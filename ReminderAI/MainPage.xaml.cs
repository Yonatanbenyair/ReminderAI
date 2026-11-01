namespace ReminderAI
{
    public static class FontHelper
    {
        public const string OPEN_EYE_ICON = "\ue8f5";   // Unicode for open eye icon
        public const string CLOSED_EYE_ICON = "\ue8f4"; // Unicode for closed eye icon
    }

    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void TogglePasswordButton_Clicked(object sender, EventArgs e)
        {
            var visBtn = sender as Button;
            PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
            if (PasswordEntry.IsPassword)
                visBtn!.Text = FontHelper.CLOSED_EYE_ICON;
            else
                visBtn!.Text = FontHelper.OPEN_EYE_ICON;
        }
    }
}