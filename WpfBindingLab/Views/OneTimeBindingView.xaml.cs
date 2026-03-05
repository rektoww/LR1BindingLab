using System;
using System.Windows;
using System.Windows.Controls;
using WpfBindingLab.Services;

namespace WpfBindingLab.Views
{
    public partial class OneTimeBindingView : UserControl
    {
        public OneTimeBindingView()
        {
            InitializeComponent();
        }

        private void ChangeValue_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.OneTimeBindingViewModel)DataContext;
            vm.Message = string.Format(
                "Я был Питер-Паркером в: {0:T}",
                DateTime.Now);

            var message = string.Format(
                "Значение в ViewModel изменено!\nСейчас в ViewModel: {0}\n\nВерхний TextBlock обновился\nНижний TextBox НЕ обновился",
                vm.Message);

            MessageBox.Show(
                message,
                "OneTime Demo",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void UpdateTextBox_Click(object sender, RoutedEventArgs e)
        {
            var binding = OneTimeTextBox.GetBindingExpression(TextBox.TextProperty);
            binding?.UpdateTarget();

            var vm = (ViewModels.OneTimeBindingViewModel)DataContext;
            var message = string.Format(
                "TextBox обновлен вручную!\nТеперь показывает: {0}",
                vm.Message);

            MessageBox.Show(
                message,
                "Ручное обновление",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}