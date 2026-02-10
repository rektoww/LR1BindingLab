using System.Windows;
using System.Windows.Controls;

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

            MessageBox.Show("Значения сброшены к исходным.\n\n" +
                           "Обратите внимание: все OneWay элементы обновились автоматически!",
                           "OneWay Binding Demo",
                           MessageBoxButton.OK,
                           MessageBoxImage.Information);
        }
    }
}