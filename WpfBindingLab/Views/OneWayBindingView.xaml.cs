using System.Windows;
using System.Windows.Controls;
using CodingSeb.Localization;

namespace WpfBindingLab.Views
{
    public partial class OneWayBindingView : UserControl
    {
        public OneWayBindingView()
        {
            InitializeComponent();
        }

        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.OneWayBindingViewModel)DataContext;
            vm.ChangeStatus();
        }

        private void ResetValues_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.OneWayBindingViewModel)DataContext;
            vm.ResetValues();

            MessageBox.Show(Loc.Tr("Msg.OneWay.Reset.Body"),
                           Loc.Tr("Msg.OneWay.Reset.Title"),
                           MessageBoxButton.OK,
                           MessageBoxImage.Information);
        }
    }
}