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
            //var navPage = new NavigationPage(new SignIn());
            //return new Window(navPage);
            return new Window(new AppShell());
        }
    }
}