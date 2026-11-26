using ReminderAI.Views;
namespace ReminderAI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var navPage = new NavigationPage(new SignUp());
            return new Window(navPage);
        }
    }
}