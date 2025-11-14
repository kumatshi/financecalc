using System;
using System.Windows;
using System.Threading.Tasks;

namespace HotelManagement
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            await Database.TestConnectionAsync();
        }
    }
}
