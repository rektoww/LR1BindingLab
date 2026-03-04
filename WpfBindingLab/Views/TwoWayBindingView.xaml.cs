using System;
using System.Windows;
using System.Windows.Controls;
using CodingSeb.Localization;

namespace WpfBindingLab.Views
{
    public partial class TwoWayBindingView : UserControl
    {
        public TwoWayBindingView()
        {
            InitializeComponent();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.TwoWayBindingViewModel)DataContext;
            vm.SpiderText = Loc.Tr("Vm.TwoWay.SpiderText");
        }

        private void ChangeProperty_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.TwoWayBindingViewModel)DataContext;
            vm.SpiderText = string.Format(Loc.Tr("Vm.TwoWay.ChangedAt"), DateTime.Now);
        }
    }
}