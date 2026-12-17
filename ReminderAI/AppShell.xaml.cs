using ReminderAI.ViewModels;
using ReminderAI.Views;

namespace ReminderAI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            BindingContext = new AppShellViewModel();
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
            Routing.RegisterRoute(nameof(SignUp), typeof(SignUp));
        }
    }
}
