using System.Windows;
using WpfApp1;
using WpfApp1.Models;
namespace WpfApp1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            using (var context = new WpfApp9Context())
            {
                // Убедитесь, что вызван EnsureCreated()
                DbInitializer.Initialize(context);
            }
        }
    }
}


