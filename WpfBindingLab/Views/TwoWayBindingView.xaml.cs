using System;
using System.Windows;
using System.Windows.Controls;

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
            vm.SpiderText = "Я - Человек-паук";
        }

        private void ChangeProperty_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.TwoWayBindingViewModel)DataContext;
            vm.SpiderText = $"Изменено в {DateTime.Now:T}";
        }
    }
}