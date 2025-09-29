using System.Windows;
using System.Data.Entity;
using QLyChiTieu.Data;

namespace QLyChiTieu
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            Database.SetInitializer(new AppDbInitializer());
            base.OnStartup(e);
        }
    }
}
