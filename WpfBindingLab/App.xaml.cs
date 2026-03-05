using System.Windows;
using WpfBindingLab.Services;

namespace WpfBindingLab
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            LocalizationService.Instance.SetCulture("ru-RU");
        }
    }
}
